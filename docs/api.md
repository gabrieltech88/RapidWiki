# API HTTP

A API usa o prefixo `/app/v1`. Envie JSON em camelCase para os corpos indicados e `multipart/form-data` para uploads. Os IDs são GUIDs representados como strings no JSON. Os valores de `status` de procedimentos são `Rascunho` e `Publicado`. Envie o cookie de sessão nas operações autenticadas. O [guia de autenticação](authentication.md) explica como obtê-lo.

Cada seção traz o prefixo completo do grupo. Os sufixos nas tabelas são relativos a esse prefixo. **Sessão** indica qualquer usuário autenticado, sujeito às regras de acesso do caso de uso.

## Sessão e identidade

Prefixo `/app/v1/auth`.

| Método e sufixo | Acesso | Entrada | Sucesso |
| --- | --- | --- | --- |
| `POST /sign_in` | Anônimo | `{email, password}` | `200`, `{id, role}` e cookie |
| `GET /me` | Sessão | — | `200`, `{id, nome, role, deveAlterarSenha}` |
| `PUT /change_password` | Sessão | `{senhaAtual, novaSenha}` | `204` |
| `POST /sign_out` | Sessão | — | `204`, encerra a sessão |
| `POST /create_role` | `Admin` | `{roleName}` | `201`, GUID da role como string |

## Usuários

Prefixo `/app/v1/auth`. Todas estas rotas exigem `Admin`.

| Método e sufixo | Entrada | Sucesso |
| --- | --- | --- |
| `GET /get_users` | Query `page` (padrão 1), `search` opcional por nome | `200`, página de usuários |
| `POST /create_user` | `{nome, email, password, departamentoIds, role, gerente}` | `201`, `{id}` |
| `PUT /update_user` | `{id, nome, email, departamentosIds, role, gerente}` | `200`, GUID do usuário como string |
| `PUT /update_user_status` | `{id, ativo}` | `204` |

O item de usuário contém `id`, `nome`, `email`, `role`, `ativo`, `gerente` e `departamentos`, com `{id, nome}` em cada vínculo. `gerente` (booleano, `false` quando omitido) marca quem aprova GMUD emergencial. A criação usa `departamentoIds` (array de GUIDs, vazio por padrão). A atualização usa `departamentosIds` (array de GUIDs com pelo menos um departamento).

## Departamentos

Prefixo `/app/v1/departamento`.

| Método e sufixo | Acesso | Entrada | Sucesso |
| --- | --- | --- | --- |
| `GET /get_all_departamentos` | Sessão | — | `200`, lista de `{id, nome}` no escopo do usuário |
| `GET /favoritos` | Sessão | — | `200`, lista de `{id, nome}` dos favoritos acessíveis |
| `PUT /{id}/favorito` | Sessão | GUID na rota | `204`, inclusive se já for favorito |
| `DELETE /{id}/favorito` | Sessão | GUID na rota | `204`, inclusive se o favorito já estiver ausente |
| `GET /get_departamentos_para_procedimento` | `Admin` ou `Editor` | — | `200`, lista de `{id, nome}` para seleção no formulário |
| `POST /create_departamento` | `Admin` | `{nome}` | `201`, `{id, nome}` |
| `PUT /update_departamento` | `Admin` | `{id, nome}` | `200`, GUID do departamento como string |
| `DELETE /delete_departamento/{id}` | `Admin` | GUID na rota | `204`; `409` se o departamento aparece em GMUDs (setor impactado ou ocorrência) |

Os três endpoints de favoritos usam a conta da sessão. A inclusão retorna `404` quando o departamento não existe ou está fora do escopo de acesso. A listagem omite departamentos cujo acesso foi revogado. A remoção aceita o GUID do departamento mesmo após a revogação.

## Procedimentos e rascunhos

Prefixo `/app/v1/procedimento`. Os handlers e repositórios aplicam o escopo de leitura, edição e exclusão descrito em [Autenticação](authentication.md#perfis-e-escopo-de-acesso) e as transições em [Backend](backend.md#procedimentos-e-rascunhos).

| Método e sufixo | Acesso | Entrada | Sucesso |
| --- | --- | --- | --- |
| `GET /get_procedimentos` | Sessão | Query `page`, `search`, `departamentoId` e `status` | `200`, página de procedimentos |
| `GET /get_procedimento_by_id/{id}` | Sessão | GUID na rota | `200`, detalhe do procedimento |
| `GET /{id}/pdf` | Sessão e permissão de leitura | GUID na rota | `200`, PDF para download |
| `GET /get_procedimento_for_edit/{id}` | `Admin` ou `Editor` | GUID na rota | `200`, detalhe para edição, priorizando a revisão existente de publicado |
| `GET /get_rascunhos` | `Admin` ou `Editor` | Query `page` e `search` | `200`, página de rascunhos |
| `POST /create_procedimento` | `Admin` ou `Editor` | `{titulo, descricao, departamentosIds, conteudo, status}` | `201`, GUID do procedimento como string |
| `PUT /update_procedimento` | `Admin` ou `Editor` | Mesmos campos da criação mais `id` | `200`, GUID do procedimento como string |
| `DELETE /delete_procedimento/{id}` | `Admin` ou `Editor` | GUID do procedimento na rota | `204` |
| `DELETE /delete_rascunho/{id}` | `Admin` ou `Editor` | GUID do procedimento na rota | `204` |

- A busca nas listas de procedimentos e rascunhos usa título ou descrição. `departamentoId` e `status` são filtros opcionais dos procedimentos. Para `User`, a lista é limitada a publicados e pedir explicitamente `Rascunho` gera `403`.
- O item de procedimento inclui `id`, `titulo`, `descricao`, `conteudo`, `autor` (`{id, nome}`), `atualizadoEm` e `status`. O detalhe adiciona `criadoEm` e `departamentos`, com `{id, nome}` por vínculo.
- O item de rascunho inclui `id` do procedimento, `titulo`, `descricao`, `autorId`, `autorNome`, `editorId`, `editorNome`, `atualizadoEm` e `possuiVersaoPublicada`.
- `conteudo` é uma string. O editor atual envia JSON Tiptap serializado dentro da string. A SPA também renderiza Markdown legado. `departamentosIds` é um array com pelo menos um GUID de departamento existente.

### Baixar PDF

`GET /app/v1/procedimento/{id}/pdf` devolve `application/pdf` e `Content-Disposition: attachment` com o nome do procedimento sanitizado e a extensão `.pdf`. A resposta usa `Cache-Control: no-store`. A política CORS expõe `Content-Disposition` para que a SPA leia o nome do arquivo.

O endpoint aplica as mesmas permissões e seleciona a mesma versão que a leitura do procedimento. Devolve `401` sem sessão, `403` quando o perfil não pode ler um rascunho inicial, `404` quando o procedimento não existe ou está fora do escopo do usuário e `503` quando a geração está indisponível ou a capacidade está ocupada.

## Imagens e arquivos

Prefixo `/app/v1/arquivo`.

| Método e sufixo | Acesso | Entrada | Sucesso |
| --- | --- | --- | --- |
| `POST /upload_image` | Sessão | Multipart `file` | `200`, `{url}` |
| `GET /image/{fileName}` | Sessão | Nome da imagem na rota | `200`, stream com MIME de imagem |
| `POST /upload_arquivo` | Sessão | Multipart `file` e `departamentoIds` (um campo por GUID) | `200`, GUID do arquivo como string |
| `GET /get_arquivos` | Sessão | Query `page` (padrão 1), `search` e `departamentoId` opcionais | `200`, página de arquivos acessíveis |
| `GET /download_arquivo/{arquivoId}` | Sessão | GUID na rota | `200`, anexo `application/octet-stream` com nome do arquivo |
| `DELETE /delete_arquivo/{arquivoId}` | `Admin` | GUID na rota | `204` |

O item de arquivo inclui `id`, `nome`, `tipo`, `tamanhoBytes`, `criadoEm` e `departamentos` com `{id, nome}`. A busca usa nome ou tipo. Imagem e download aceitam requisições parciais (`206`).

Uploads vazios, grandes demais ou de tipo não aceito retornam `400` quando chegam ao controller. Imagens aceitam JPEG, PNG, WebP e GIF até 5 MiB. Arquivos aceitam `.txt`, `.cfg`, `.conf`, `.ini`, `.log`, `.json`, `.xml`, `.yaml`, `.yml`, `.csv`, `.pdf`, `.docx` e `.xlsx` até 50 MiB e requerem departamentos. Os endpoints de leitura e exclusão deste grupo retornam `404` quando o resultado esperado não está disponível. No download, isso inclui arquivo fora do escopo do usuário.

## GMUD

Prefixo `/app/v1/gmud`. O processo, os papéis e as regras estão em [GMUD](gmud.md). **Gestor** indica `Admin` ou `Editor`. **Validador do setor** é um gestor vinculado ao departamento impactado que não seja o solicitante nem o responsável técnico. Nas rotas abertas a qualquer sessão, o domínio confere o perfil, os departamentos e a marca de gerente do usuário e o vínculo com a GMUD, e responde `403` quando não conferem.

| Método e sufixo | Acesso | Entrada | Sucesso |
| --- | --- | --- | --- |
| `GET /get_gmuds` | Sessão | Query `page`, `search` (código ou título), `status`, `tipo`, `departamentoId` (setor impactado), `de` e `ate` | `200`, página de GMUDs |
| `GET /get_gmud_by_id/{id}` | Sessão | GUID na rota | `200`, detalhe com regras e ações do usuário |
| `GET /get_usuarios` | Gestor | — | `200`, lista de `{id, nome}` dos usuários ativos |
| `GET /get_ambientes` | Sessão | — | `200`, lista fixa de ambientes afetados (texto) |
| `POST /create_gmud` | Gestor | Formulário da GMUD e `gmudOrigemId` opcional (GMUD concluída corrigida por esta) | `201`, GUID da GMUD como string |
| `PUT /update_gmud` | Gestor (solicitante) | Formulário da GMUD mais `id` | `200`, GUID da GMUD como string |
| `DELETE /delete_gmud/{id}` | Gestor (solicitante) | GUID na rota | `204`; somente rascunho nunca enviado |
| `POST /{id}/enviar` | Gestor (solicitante) | — | `204` |
| `PUT /{id}/setores/{setorId}/validacao` | Sessão (validador do setor) | `{status, observacao}`: `DeAcordo` ou `NaoDeAcordo`; observação obrigatória em `NaoDeAcordo`. Aceito em `EmValidacao`. O último De acordo aprova a GMUD; Não de acordo a devolve para rascunho | `204` |
| `POST /{id}/cancelar` | Gestor (solicitante) | `{motivo}` obrigatório | `204` |
| `POST /{id}/iniciar_execucao` | Sessão (responsável técnico ou validador de setor impactado) | — | `204` |
| `PUT /{id}/passos/{passoId}` | Sessão (responsável técnico ou validador de setor impactado) | `{status}`: `Pendente`, `Feito`, `Pulado` ou `Falhou` | `204` |
| `PUT /{id}/comunicacoes/{comunicacaoId}` | Sessão (solicitante, responsável técnico ou validador de setor impactado) | `{enviada}` | `204` |
| `POST /{id}/encerrar_execucao` | Sessão (responsável técnico ou validador de setor impactado) | `{fimReal, resultado, observacoes}`: `Sucesso`, `SucessoComRessalvas` ou `Revertida` | `204`; a GMUD vai para `ValidacaoExecucao` |
| `PUT /{id}/setores/{setorId}/avaliacao` | Sessão (validador do setor) | `{status, comentario}`: `SemRessalvas` ou `ComRessalvas`; comentário obrigatório. Aceito em `ValidacaoExecucao`. O último comentário conclui a GMUD (na emergencial, se o gerente já aprovou) | `204` |
| `POST /{id}/aprovar` | Sessão (usuário marcado como gerente, exceto o solicitante) | `{parecer}` opcional | `204`; só GMUD emergencial em execução ou em validação da execução. Conclui a GMUD se todos os setores já comentaram |
| `POST /{id}/ocorrencias` | Sessão | `{tipo, descricao, departamentoId}`: `Problema`, `ImpactoAcimaDoPrevisto` ou `Outro`; setor opcional. Até 10 dias após a conclusão | `201`, GUID da ocorrência como string |

- A seleção de setores no formulário usa `GET /app/v1/departamento/get_departamentos_para_procedimento`, que devolve todos os departamentos para gestores.
- O período da lista seleciona janelas previstas que se sobrepõem a `de`–`ate`. GMUDs sem data prevista ficam fora quando o filtro é usado. A lista é ordenada pela última atualização e tem oito itens por página.
- Datas são enviadas e devolvidas em ISO 8601 UTC (sufixo `Z`). Enums trafegam como texto.

### Formulário da GMUD

```json
{
  "titulo": "Troca do roteador do site Centro",
  "tipo": "Normal",
  "prioridade": "Alta",
  "oQueSeraFeito": "Substituir o roteador de borda.",
  "justificativa": "Equipamento sem suporte do fabricante.",
  "riscoNaoImplementacao": "Uma falha sem suporte deixa o site Centro fora do ar.",
  "protocolosIxc": ["123456"],
  "ambientesAfetados": ["INFRAESTRUTURA - POP", "SISTEMA - IXC"],
  "haveraIndisponibilidade": true,
  "duracaoIndisponibilidadeMinutos": 30,
  "impactaClientes": true,
  "quantidadeClientes": 120,
  "risco": "Medio",
  "mitigacao": "Equipamento reserva no local.",
  "inicioPrevisto": "2026-12-20T05:00:00Z",
  "fimPrevisto": "2026-12-20T08:00:00Z",
  "deadline": "2026-12-20T09:00:00Z",
  "pontoNaoRetorno": "2026-12-20T07:00:00Z",
  "precisaBackup": true,
  "backupResponsavel": "Equipe de redes",
  "backupEm": "2026-12-19T20:00:00Z",
  "criterioRollback": "Sessões BGP não restabelecidas em 20 minutos.",
  "tempoRollbackMinutos": 30,
  "responsavelTecnicoId": "44444444-4444-4444-8444-444444444444",
  "setores": [
    {"departamentoId": "22222222-2222-4222-8222-222222222222", "tipoImpacto": "Indisponivel", "descricao": "Sem acesso durante a troca."}
  ],
  "passosExecucao": [{"descricao": "Salvar a configuração atual", "responsavel": "Equipe de redes"}],
  "passosRollback": [{"descricao": "Reinstalar o roteador antigo", "responsavel": "Equipe de campo"}],
  "comunicacoes": [{"parte": "Clientes do site Centro", "contato": "Central de atendimento", "canal": "Email", "momento": "Antes"}]
}
```

Valores aceitos: `tipo` `Normal` ou `Emergencial`; `prioridade` `Baixa`, `Media`, `Alta` ou `Critica`; `ambientesAfetados` só textos de `GET /get_ambientes` (repetidos são ignorados e a ordem segue a lista); `protocolosIxc` com até 50 caracteres cada (vazios e repetidos são ignorados); `risco` `Baixo`, `Medio` ou `Alto`; `tipoImpacto` `Indisponivel`, `Degradado` ou `SemImpacto`; `canal` `Email`, `Telefone`, `WhatsApp` ou `Chamado`; `momento` `Antes`, `Inicio`, `Fim` ou `Rollback`. Só o título é obrigatório para salvar o rascunho; as demais exigências são as regras de envio. A criação e a edição recusam com `400` ambientes fora da lista, departamentos inexistentes e responsável técnico que não seja usuário ativo. Não há validador no formulário.

### Detalhe

O detalhe traz todos os campos do formulário, com `solicitante`, `responsavelTecnico`, `aprovador` (gerente da emergencial), `validador` e `avaliador` como `{id, nome}` e os setores com `departamento` `{id, nome}`. Inclui também:

| Campo | Conteúdo |
| --- | --- |
| `codigo`, `status`, `aprovadoEm`, `parecerAprovacao`, `aprovacaoPendente` | Situação da GMUD. `codigo` é `null` até o primeiro envio |
| `gmudOrigem`, `correcoes[]` | `{id, codigo, titulo, status}` da GMUD corrigida e das GMUDs de correção |
| `inicioReal`, `fimReal`, `resultado`, `observacoesEncerramento`, `concluidaEm`, `ocorrenciasAte` | Encerramento e fim do prazo para ocorrências |
| `ocorrencias[]` | `id`, `tipo`, `descricao`, `departamento` (`{id, nome}` ou `null`), `registradaPor`, `registradaEm` |
| `setores[]` | `id`, `departamento`, `tipoImpacto`, `descricao`, `validador`, `statusValidacao` (`Pendente`, `DeAcordo` ou `NaoDeAcordo`), `observacaoValidacao`, `validadoEm`, `avaliador`, `statusAvaliacao` (`Pendente`, `SemRessalvas` ou `ComRessalvas`), `comentarioAvaliacao`, `avaliadoEm`. Validador e avaliador são quem registrou |
| `passosExecucao[]`, `passosRollback[]` | `id`, `ordem`, `descricao`, `responsavel`, `status`, `executadoEm`, `executadoPor` |
| `comunicacoes[]` | `id`, `ordem`, `parte`, `contato`, `canal`, `momento`, `enviada`, `enviadaEm`, `enviadaPor` |
| `historico[]` | `id`, `acao`, `papel` (`Solicitante`, `Gerente`, `ResponsavelTecnico` ou `Validador`), `statusAnterior`, `statusNovo`, `comentario`, `data`, `usuario` |
| `regrasEnvio[]`, `regrasValidacao[]`, `regrasEncerramento[]`, `regrasConclusao[]` | `{codigo, etapa, descricao, situacao, mensagem}`; `situacao` é `Ok`, `Erro`, `Alerta` ou `NaoAplicavel`. As de validação (V01) vêm em `EmValidacao`; as de encerramento (F), em `EmExecucao`; as de conclusão (C01, C02), em `EmExecucao` e `ValidacaoExecucao` |
| `acoes` | `podeEditar`, `podeExcluir`, `podeEnviar`, `podeCancelar`, `setoresParaValidar` (IDs), `podeAprovarEmergencial`, `podeIniciarExecucao`, `podeRegistrarPassos`, `podeRegistrarComunicacoes`, `podeEncerrarExecucao`, `setoresParaAvaliar` (IDs), `podeRegistrarOcorrencia` e `podeCriarCorrecao`, calculados para o usuário da sessão |

Status: `Rascunho`, `EmValidacao`, `Aprovada`, `EmExecucao`, `ValidacaoExecucao`, `Concluida` ou `Cancelada`.

O item da lista contém `id`, `codigo`, `titulo`, `tipo`, `prioridade`, `status`, `risco`, `inicioPrevisto`, `fimPrevisto`, `impactaClientes`, `quantidadeClientes`, `aprovacaoPendente`, `solicitante`, `responsavelTecnico`, `setores` (`{id, nome}`), `quantidadeOcorrencias` e `atualizadoEm`.

### Erros da GMUD

| Código | Situação |
| --- | --- |
| `400` | Operação incompatível com o status, dado inválido (título acima de 120 caracteres, protocolo acima de 50, ambiente fora da lista, motivo vazio, Não de acordo sem motivo, comentário da execução vazio, ocorrência sem descrição ou fora do prazo), aprovação de gerente em GMUD normal ou já aprovada, correção de GMUD não concluída ou referência inexistente |
| `403` | Perfil insuficiente, usuário que não responde pelo setor (inclusive solicitante e responsável técnico), aprovação sem a marca de gerente ou usuário sem vínculo com a operação na GMUD |
| `404` | GMUD inexistente |
| `422` | Regra de bloqueio em erro. O Problem Details traz `detail` com as pendências e a extensão `regras` com todas as regras avaliadas |

```json
{
  "status": 422,
  "title": "A GMUD não atende às regras da etapa",
  "detail": "E06: O backup precisa ser feito antes do início da janela.",
  "regras": [
    {"codigo": "E06", "etapa": "Envio", "descricao": "Backup com responsável e feito antes do início", "situacao": "Erro", "mensagem": "O backup precisa ser feito antes do início da janela."}
  ]
}
```

## Paginação

As listas paginadas usam `page` a partir de 1, a API normaliza valores inferiores a 1 e os tamanhos são fixados em oito itens. Respostas incluem `items`, `page`, `pageSize` e `totalItems`. No primeiro acesso, envie `page=1`.

## Erros e respostas HTTP

| Código | Origem |
| --- | --- |
| `400` | Binding inválido em `[ApiController]`, validações explícitas de upload, `ArgumentNullException` ou operação inválida da GMUD tratadas pelos handlers registrados |
| `401` | Challenge de autenticação em endpoint protegido sem sessão válida |
| `403` | Perfil insuficiente ou `UnauthorizedAccessException` tratada em `Program.cs`, incluindo credenciais inválidas e conta desativada no login |
| `404` | Resposta explícita de imagem ou arquivo indisponível, GMUD inexistente ou rota não encontrada, inclusive se uma restrição `:guid` não corresponder |
| `409` | `ConflictException`, usada ao excluir um departamento que aparece em GMUDs |
| `422` | Regra de bloqueio da GMUD em erro |
| `500` | Falha não tratada pelo pipeline como erro de cliente |

O formato depende da origem da resposta. Binding e handlers registrados usam respostas do tipo Problem Details. Validações explícitas de upload podem devolver texto. Respostas vazias do controller podem passar pelo mapeamento de erros de `[ApiController]`. `Program.cs` registra os handlers de `ArgumentNullException`, `UnauthorizedAccessException`, `ConflictException` e das exceções da GMUD. As classes para `ArgumentException`, `InvalidOperationException` e `KeyNotFoundException` existem, mas não estão registradas no pipeline atual. Portanto, uma exceção dessas em um caso de uso não garante `400` ou `404`.

## Exemplos

Os exemplos usam dados fictícios e omitem o valor do cookie. Em chamadas protegidas, reaproveite a sessão emitida pelo login, como faz a SPA com Axios.

### Entrar e consultar perfil

```http
POST /app/v1/auth/sign_in
Content-Type: application/json

{"email":"editor@example.invalid","password":"<senha-local>"}
```

O login responde com `200 OK` e inclui `Set-Cookie`.

```json
{"id":"11111111-1111-4111-8111-111111111111","role":"Editor"}
```

Na mesma sessão, `GET /app/v1/auth/me` retorna o perfil.

```json
{"id":"11111111-1111-4111-8111-111111111111","nome":"Pessoa de Exemplo","role":"Editor","deveAlterarSenha":false}
```

### Criar um procedimento em rascunho

Substitua o GUID do departamento por um departamento existente no banco local.

```http
POST /app/v1/procedimento/create_procedimento
Content-Type: application/json

{
  "titulo": "Procedimento de exemplo",
  "descricao": "Descrição para desenvolvimento",
  "departamentosIds": ["22222222-2222-4222-8222-222222222222"],
  "conteudo": "{\"type\":\"doc\",\"content\":[{\"type\":\"paragraph\",\"content\":[{\"type\":\"text\",\"text\":\"Texto de exemplo.\"}]}]}",
  "status": "Rascunho"
}
```

A API responde com `201 Created` e o identificador como string JSON.

```json
"33333333-3333-4333-8333-333333333333"
```

## OpenAPI

A API referencia `Microsoft.AspNetCore.OpenApi` e chama `AddOpenApi()`. O [pipeline atual](../RapidWiki.Backend/RapidWiki.Api/Program.cs) não mapeia `MapOpenApi()` nem configura Swagger UI. Use os [controllers](../RapidWiki.Backend/RapidWiki.Api/Controllers/) e os [requests e DTOs da Application](../RapidWiki.Backend/RapidWiki.Application/) como referência para conferir contratos.
