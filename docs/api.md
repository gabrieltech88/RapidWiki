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
| `POST /create_user` | `{nome, email, password, departamentoIds, role}` | `201`, `{id}` |
| `PUT /update_user` | `{id, nome, email, departamentosIds, role}` | `200`, GUID do usuário como string |
| `PUT /update_user_status` | `{id, ativo}` | `204` |

O item de usuário contém `id`, `nome`, `email`, `role`, `ativo` e `departamentos`, com `{id, nome}` em cada vínculo. A criação usa `departamentoIds` (array de GUIDs, vazio por padrão). A atualização usa `departamentosIds` (array de GUIDs com pelo menos um departamento).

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
| `DELETE /delete_departamento/{id}` | `Admin` | GUID na rota | `204` |

Os três endpoints de favoritos usam a conta da sessão. A inclusão retorna `404` quando o departamento não existe ou está fora do escopo de acesso. A listagem omite departamentos cujo acesso foi revogado. A remoção aceita o GUID do departamento mesmo após a revogação.

A exclusão de um departamento retorna `409` enquanto ele estiver vinculado a uma [versão publicada ou rascunho de mapa mental](mind-maps.md#domínio-e-persistência).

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

## Mapas mentais

O Hub SignalR usa `/app/v1/hubs/mind-maps` com autenticação existente. A sala trabalha sobre a revisão ativa. Veja [contratos, eventos e códigos](mind-maps.md#colaboração-em-tempo-real).


O prefixo `/app/v1/mapamental` oferece consultas de publicados, catálogo paginado e gestão de revisões com controle de versão. Confira os [contratos HTTP de mapas mentais](mind-maps.md#contratos-rest). As rotas autenticadas `GET {id}/pdf` e `GET {id}/svg` baixam um snapshot autorizado. As duas aceitam `revisaoId` e `versao` para uma revisão editável. Veja os [parâmetros e códigos de exportação](mind-maps.md#exportação-png-e-pdf).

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

## Paginação

As listas paginadas usam `page` a partir de 1, a API normaliza valores inferiores a 1 e os tamanhos são fixados em oito itens. Respostas incluem `items`, `page`, `pageSize` e `totalItems`. No primeiro acesso, envie `page=1`.

## Erros e respostas HTTP

| Código | Origem |
| --- | --- |
| `400` | Binding inválido em `[ApiController]`, validações explícitas de upload ou `ArgumentNullException` tratada pelo handler registrado |
| `401` | Challenge de autenticação em endpoint protegido sem sessão válida |
| `403` | Perfil insuficiente ou `UnauthorizedAccessException` tratada em `Program.cs`, incluindo credenciais inválidas e conta desativada no login |
| `404` | Resposta explícita de imagem ou arquivo indisponível ou rota não encontrada, inclusive se uma restrição `:guid` não corresponder |
| `500` | Falha não tratada pelo pipeline como erro de cliente |

O formato depende da origem da resposta. Binding e handlers registrados usam respostas do tipo Problem Details. Validações explícitas de upload podem devolver texto. Respostas vazias do controller podem passar pelo mapeamento de erros de `[ApiController]`. As classes para `ArgumentException`, `InvalidOperationException`, `KeyNotFoundException` e `ConflictException` existem, mas não estão registradas no pipeline atual. Portanto, uma exceção dessas em um caso de uso não garante `400`, `404` ou `409`.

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

## Recuperação de senha

| Método e rota pública | Corpo JSON | Resposta |
| --- | --- | --- |
| `POST /app/v1/auth/forgot-password` | `email` | 202 com `message` genérica para e-mail válido. 400 para formato inválido. |
| `POST /app/v1/auth/reset-password` | `email`, `token` Base64 URL e `password` | 204 com encerramento da sessão do navegador após sucesso. 400 com `code` igual a `invalid_reset_link` ou `password_policy` para as rejeições do fluxo. |

Ambas as rotas aplicam limite por IP (429) e aceitam até 8 KiB de corpo. O limite por conta na solicitação mantém a resposta 202 para preservar a privacidade da conta. A API pode enviar `Retry-After` com o prazo do limitador. Os dados do fragmento são enviados no corpo JSON exclusivamente na redefinição. [Fluxo e limites](authentication.md#recuperação-de-senha)
