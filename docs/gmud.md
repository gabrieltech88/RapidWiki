# GMUD — Gestão de Mudanças

A GMUD registra cada mudança em rede, infraestrutura, telefonia ou sistemas antes de ser executada: o que será feito, quais ambientes, setores e clientes são afetados, o plano, o rollback e quem executa. Os setores impactados validam o plano antes da execução e comentam a execução depois dela. Concluída, a GMUD guarda o resultado e as ocorrências percebidas nos dias seguintes. O objetivo é tirar o combinado da conversa, deixar o impacto visível para todos os departamentos e permitir medir a qualidade das mudanças.

O módulo é uma versão enxuta do briefing original de GMUD. Foram mantidos a janela com deadline e ponto de não retorno, o plano com rollback, a validação por setor e a lista de comunicação. Ficaram de fora comitês, aprovação por gestor na GMUD normal, matriz de risco P × I, cadastros administráveis e prazos configuráveis.

## Situação da implementação

| Etapa | Conteúdo | Situação |
| --- | --- | --- |
| 1 | Domínio, regras de validação, testes, persistência e migration `AddGmud` | Concluída |
| 2 | Casos de uso e API (veja [API](api.md#gmud)), incluindo validação por setor, ocorrências e GMUD de correção | Concluída |
| 3 | Telas de lista, formulário e detalhe (veja [Frontend](frontend.md#gmud)) | Concluída |
| 4 | Execução, validação da execução, ocorrências, correção e histórico na tela de detalhe | Concluída |
| 5 | Revisão do fluxo: validação sem gestor, validação da execução, gerente para a emergencial, prioridade, risco da não implementação, protocolos IXC e ambientes afetados | Concluída |
| Depois | PDF, anexos, alerta de janelas sobrepostas, notificações por e-mail e indicadores | Fora do escopo atual |

### Pontos em aberto

Decisões tomadas na revisão do fluxo (etapa 5) que ainda precisam de confirmação do proprietário:

- **Setor sem validador:** um departamento impactado sem nenhum `Editor` ou `Admin` vinculado, além do solicitante e do responsável técnico, trava a GMUD em validação. Não há aviso no formulário nem no envio.
- **Não de acordo:** sem gestor para devolver, a posição Não de acordo devolve a GMUD para Rascunho e zera a validação de todos os setores.
- **Solicitante e responsável técnico** não validam nem comentam a execução da própria GMUD, mesmo vinculados ao setor.
- **Prioridade** usa Baixa, Média, Alta e Crítica, com Média como padrão; não altera regras nem prazos.
- **Obrigatórios para enviar:** risco da não implementação e pelo menos um ambiente afetado. O protocolo IXC é opcional.
- **Ambientes** são uma lista fixa no código; "COMERCIAL - PAGEMENTOS" do pedido original foi grafado como "COMERCIAL - PAGAMENTOS".
- O status **Reprovada** deixou de existir: sem gestor, não há quem reprove. Para desistir, o solicitante cancela.

## Papéis

| Papel | Quem é | Pode |
| --- | --- | --- |
| Solicitante | Usuário `Editor` ou `Admin` que criou a GMUD | Editar em Rascunho ou Aprovada, enviar para validação, cancelar e excluir rascunho nunca enviado |
| Validador do setor | `Editor` ou `Admin` vinculado ao departamento impactado, exceto o solicitante e o responsável técnico da GMUD | Dar **De acordo** ou **Não de acordo** com o plano, comentar a execução e operar a execução: iniciar, registrar passos e comunicações e encerrar |
| Responsável técnico | Usuário da wiki escolhido na GMUD | Iniciar a execução, registrar passos e comunicações e encerrar a execução |
| Gerente | Usuário com a marca **Gerente** no cadastro (veja [Autenticação](authentication.md)) | Aprovar a GMUD emergencial depois da execução |
| Qualquer usuário | Todo usuário autenticado | Consultar todas as GMUDs e registrar ocorrências até 10 dias após a conclusão |

Não se escolhe validador ao abrir a GMUD. Qualquer `Editor` ou `Admin` vinculado ao departamento responde pelo setor, e quem registra a posição fica gravado no setor como validador (antes da execução) ou avaliador (depois). O vínculo com departamentos é o mesmo do cadastro de usuários. Um setor sem nenhum `Editor` ou `Admin` vinculado, além do solicitante e do responsável técnico, não consegue validar a GMUD.

O solicitante não valida a própria GMUD, mesmo que esteja vinculado ao setor: sem aprovação de gestor, isso seria aprovar o próprio pedido. O responsável técnico não valida a GMUD que executa, mas pode validar outras, solicitadas por qualquer pessoa.

O responsável técnico costuma estar em campo. Por isso, quem responde por um setor impactado também opera a execução no sistema. A auditoria deixa claro quem fez cada coisa: o histórico guarda o usuário e o **papel** (Solicitante, Validador, Responsável técnico ou Gerente) de cada ação, e cada passo, comunicação, validação e comentário guarda quem registrou e quando.

O perfil de quem cria e edita GMUD (`Editor` ou `Admin`) é conferido pela API. O restante — setor, marca de gerente e vínculo com a GMUD — é conferido pelo domínio e resulta em `403` quando não confere.

## Fluxo de status

```mermaid
stateDiagram-v2
    [*] --> Rascunho
    Rascunho --> EmValidacao: Enviar (Normal)
    Rascunho --> EmExecucao: Iniciar execução (Emergencial)
    EmValidacao --> Aprovada: Último setor De acordo
    EmValidacao --> Rascunho: Setor Não de acordo (motivo)
    Aprovada --> EmValidacao: Editar
    Aprovada --> EmExecucao: Iniciar execução
    EmExecucao --> ValidacaoExecucao: Encerrar execução
    ValidacaoExecucao --> Concluida: Último setor comenta (e gerente aprovou, na emergencial)
    Rascunho --> Cancelada: Cancelar (motivo)
    EmValidacao --> Cancelada: Cancelar (motivo)
    Aprovada --> Cancelada: Cancelar (motivo)
    Concluida --> [*]: 10 dias para ocorrências
    Cancelada --> [*]
```

| Transição | Quem | Condição |
| --- | --- | --- |
| Rascunho → Em validação | Solicitante | Tipo Normal; regras de envio sem erro. Gera o código no primeiro envio |
| Rascunho → Em execução | Responsável técnico ou validador de setor impactado | Tipo Emergencial; regras de envio sem erro. Gera o código e deixa a aprovação do gerente pendente |
| Em validação → Aprovada | Validador do setor | Automática quando o último setor registra De acordo (V01) |
| Em validação → Rascunho | Validador do setor | Não de acordo com motivo. O código é mantido e todas as validações são zeradas |
| Aprovada → Em validação | Solicitante | Ao salvar alterações. Regras de envio sem erro; o tipo não pode mudar; as validações são zeradas |
| Aprovada → Em execução | Responsável técnico ou validador de setor impactado | Registra o início real |
| Em execução → Validação da execução | Responsável técnico ou validador de setor impactado | Regras de encerramento sem erro. Registra fim real, resultado e observações |
| Validação da execução → Concluída | Validador do setor ou gerente | Automática quando as regras de conclusão (C01, C02) não têm erro. Registra a data de conclusão |
| Rascunho, Em validação ou Aprovada → Cancelada | Solicitante | Motivo obrigatório |

### Validação dos setores

Enquanto a GMUD está em validação, um validador de cada setor registra **De acordo** ou **Não de acordo** com o plano. Não há aprovação de gestor na GMUD normal: quando o último setor fica De acordo, a GMUD passa para Aprovada. Um setor pode mudar de posição enquanto a GMUD estiver em validação, e outro validador do mesmo setor pode registrar no lugar do primeiro; vale o último registro.

**Não de acordo** exige o motivo e devolve a GMUD para Rascunho, com o motivo no histórico. Todas as validações são zeradas, porque o plano vai mudar e os setores precisam concordar de novo. Editar uma GMUD aprovada também a devolve para validação e zera as posições.

### Validação da execução

Encerrada a execução, cada setor impactado comenta como ela o afetou, **Sem ressalvas** ou **Com ressalvas**. O comentário é obrigatório. Quando todos os setores comentam, a GMUD é concluída automaticamente. Um setor pode refazer o comentário enquanto a GMUD não for concluída.

### GMUD emergencial

A GMUD emergencial não passa pela validação prévia: o responsável técnico ou um validador de setor impactado inicia a execução direto do rascunho, depois de cumprir as regras de envio. Ela fica com **aprovação pendente** até que um **gerente** (usuário marcado no cadastro) registre a aprovação posterior, durante a execução ou na validação da execução. O solicitante não aprova a própria GMUD, mesmo sendo gerente (A01).

Depois do encerramento, os setores comentam a execução como na GMUD normal. A emergencial só é concluída quando todos os setores comentaram **e** um gerente aprovou (C01 e C02), na ordem em que acontecerem.

### Ocorrências após a conclusão

Uma GMUD concluída aceita **ocorrências** por até **10 dias corridos** a partir da conclusão. Qualquer usuário autenticado registra uma ocorrência com o tipo (Problema, Impacto acima do previsto ou Outro), a descrição e, opcionalmente, o setor afetado. A ocorrência guarda quem registrou e quando e não pode ser editada nem excluída.

Não há status de tratamento: a ocorrência serve para medir a qualidade das mudanças. Muitas GMUDs concluídas com ocorrências indicam que o planejamento ou a execução precisam melhorar, e as descrições permitem analisar o porquê. O resultado registrado no encerramento não muda. Passados os 10 dias, a GMUD continua com o status Concluída, mas está encerrada definitivamente e não aceita mais ocorrências.

### GMUD de correção

Quando um problema exige uma nova mudança planejada, um `Editor` ou `Admin` cria uma **GMUD de correção** a partir de uma GMUD concluída. A nova GMUD passa pelo fluxo normal e guarda a referência à original; a original lista as correções. Só GMUDs concluídas podem ter correções, e o vínculo é definido na criação. O formulário copia da original prioridade, protocolos IXC, ambientes, impacto, setores, responsável técnico e comunicação.

### Histórico e código

Toda transição, edição, validação e comentário de setor fica no histórico com usuário, papel, data e hora, status anterior, status novo e comentário (motivo, posição ou parecer, com o nome do setor).

O código segue o formato `GMUD-AAAA-NNNN`, sequencial dentro do ano no fuso `America/Sao_Paulo`, e só é atribuído no envio (ou no início da execução da emergencial). O índice único da coluna impede códigos repetidos; dois envios no mesmo instante podem fazer um deles falhar e precisar ser repetido. Um rascunho que nunca foi enviado não consome número e pode ser excluído. Depois do primeiro envio, a GMUD só pode ser cancelada.

## Campos

| Bloco | Campos |
| --- | --- |
| Identificação | Código, status e solicitante automáticos · título (até 120 caracteres) · tipo (Normal ou Emergencial) · prioridade (Baixa, Média, Alta, Crítica) · protocolos IXC (nenhum ou vários, até 50 caracteres cada) · GMUD de origem, quando for correção |
| Descrição | O que será feito · justificativa · **ambientes afetados**, um ou mais da lista fixa abaixo |
| Impacto | **Setores impactados**: departamento da wiki, tipo de impacto (Indisponível, Degradado, Sem impacto) e descrição · haverá indisponibilidade? e duração em minutos · impacta clientes? e quantidade estimada |
| Risco | Baixo, Médio ou Alto · mitigação · risco da não implementação |
| Janela | Início previsto · fim previsto · deadline (limite para tudo estar de volta, inclusive após rollback) · ponto de não retorno (último momento para decidir pelo rollback) · precisa de backup? com responsável e data/hora |
| Plano de execução | Passos ordenados com descrição e responsável (texto livre, aceita terceiros). Na execução: status (Feito, Pulado, Falhou), horário e usuário que registrou |
| Rollback | Critério de acionamento · tempo estimado em minutos · passos de rollback com a mesma estrutura do plano |
| Pessoas | Responsável técnico (usuário da wiki) |
| Comunicação | Partes a comunicar: parte, contato, canal (E-mail, Telefone, WhatsApp, Chamado) e momento (Antes, Início, Fim, Rollback). Na execução: enviada, quando e por quem |
| Validação por setor | Antes da execução: posição (De acordo, Não de acordo), observação, quem validou e quando. Depois: comentário (Sem ressalvas, Com ressalvas), quem comentou e quando |
| Aprovação do gerente | Só na emergencial: gerente, data/hora e parecer |
| Encerramento | Início real (automático) · fim real · resultado (Sucesso, Sucesso com ressalvas, Revertida) · observações e lições aprendidas · data de conclusão (automática) |
| Ocorrências | Tipo, descrição, setor afetado (opcional), quem registrou e quando |

Os ambientes afetados ficam em [`AmbientesGmud`](../RapidWiki.Backend/RapidWiki.Domain/Gmuds/AmbientesGmud.cs) e são servidos ao formulário por `GET get_ambientes`. Incluir um ambiente exige alterar esse arquivo e publicar:

`COMERCIAL - PAGAMENTOS` · `INFRAESTRUTURA - BACKBONE` · `INFRAESTRUTURA - CLIENTES` · `INFRAESTRUTURA - POP` · `REDE INTERNA - BASE` · `REDE INTERNA - POP` · `RESIDENCIAL - CLIENTES` · `SERVIDORES` · `SISTEMA - IXC` · `SISTEMA - WEBCHAT` · `SISTEMA - TIQUETAQUE` · `SISTEMA - POWERBI` · `SISTEMA - TRELLO` · `SISTEMA - WIKI` · `SISTEMA - ZABBIX`

## Regras de validação

As regras ficam em [`GmudRegras`](../RapidWiki.Backend/RapidWiki.Domain/Gmuds/GmudRegras.cs), uma função por regra, e são executadas pelo domínio em cada transição. Cada regra devolve `Ok`, `Erro`, `Alerta` ou `NaoAplicavel` com a mensagem do que corrigir. Somente `Erro` bloqueia a transição. Quando uma transição é recusada, a lista completa de regras avaliadas acompanha o erro.

| Código | Etapa | Regra | Tipo |
| --- | --- | --- | --- |
| E01 | Envio | Título, o que será feito, justificativa, risco da não implementação e pelo menos um ambiente afetado preenchidos. Protocolo IXC é opcional | Bloqueio |
| E02 | Envio | Pelo menos um setor impactado, sem repetição; descrição obrigatória para setor indisponível ou degradado | Bloqueio |
| E03 | Envio | Indisponibilidade exige duração; impacto em clientes exige quantidade | Bloqueio |
| E04 | Envio | Início < fim ≤ deadline, todos preenchidos | Bloqueio |
| E05 | Envio | Risco Alto exige ponto de não retorno; o ponto fica entre início e deadline; ponto + tempo de rollback ≤ deadline | Bloqueio |
| E06 | Envio | Com backup: responsável e data/hora, antes do início | Bloqueio |
| E07 | Envio | Pelo menos um passo de execução; todo passo com descrição e responsável | Bloqueio |
| E08 | Envio | Risco Médio ou Alto exige mitigação, critério de rollback, tempo de rollback e pelo menos um passo de rollback; passos de rollback sempre completos | Bloqueio |
| E09 | Envio | Responsável técnico definido | Bloqueio |
| E10 | Envio | Toda comunicação com parte, canal e momento; impacto em clientes exige pelo menos uma comunicação | Bloqueio |
| V01 | Validação | Todos os setores De acordo (mostra quantos já estão) | Painel; a aprovação é automática |
| A01 | Aprovação | O solicitante não aprova a própria GMUD emergencial | Bloqueio |
| F01 | Encerramento | Fim real e resultado preenchidos; fim real depois do início real; observações quando o resultado não for Sucesso | Bloqueio |
| F02 | Encerramento | Todo passo de execução com status; se revertida, todo passo de rollback também | Bloqueio |
| F03 | Encerramento | Comunicações previstas marcadas como enviadas (as de momento Rollback só contam se a GMUD foi revertida) | Alerta |
| C01 | Conclusão | Todos os setores comentaram a execução | Condição para concluir |
| C02 | Conclusão | Emergencial aprovada por um gerente (não se aplica à normal) | Condição para concluir |

Quem pode validar ou comentar por um setor não é uma regra do painel: a recusa vem como `403` com a explicação (solicitante, responsável técnico ou usuário sem perfil `Editor`/`Admin` vinculado ao setor).

Outras recusas geram `GmudOperacaoInvalidaException`: status incompatível com a operação, título acima de 120 caracteres, protocolo acima de 50 caracteres, ambiente fora da lista, motivo de cancelamento vazio, Não de acordo sem motivo, comentário da execução vazio, aprovação de gerente em GMUD normal ou já aprovada, ocorrência sem descrição ou fora do prazo e correção de GMUD não concluída.

## Código e persistência

| Camada | Onde |
| --- | --- |
| Domain | [`Entities/Gmud.cs`](../RapidWiki.Backend/RapidWiki.Domain/Entities/Gmud.cs) e entidades filhas `GmudSetorImpactado`, `GmudPasso`, `GmudComunicacao`, `GmudHistorico` e `GmudOcorrencia`; marca `Gerente` em [`Usuario`](../RapidWiki.Backend/RapidWiki.Domain/Entities/Usuario.cs); enums em [`Enums/GmudEnums.cs`](../RapidWiki.Backend/RapidWiki.Domain/Enums/GmudEnums.cs); regras, ator, ambientes, ações por usuário, dados de entrada e exceções em [`Gmuds/`](../RapidWiki.Backend/RapidWiki.Domain/Gmuds/) |
| Application | Casos de uso em [`Gmud/`](../RapidWiki.Backend/RapidWiki.Application/Gmud/), contrato do formulário em `GmudFormulario`, detalhe em `GmudMapper` e montagem do ator em `GmudSuporte.AtorAsync` |
| Api | [`GmudController`](../RapidWiki.Backend/RapidWiki.Api/Controllers/GmudController.cs) e [`GmudExceptionHandler`](../RapidWiki.Backend/RapidWiki.Api/ExceptionHandlers/GmudExceptionHandler.cs) |
| Infrastructure | [`GmudRepository`](../RapidWiki.Backend/RapidWiki.Infrastructure/Persistence/Repositories/GmudRepository.cs), mapeamento em `ConfigurarGmud` no [`RapidWikiDbContext`](../RapidWiki.Backend/RapidWiki.Infrastructure/Persistence/RapidWikiDbContext.cs) e migration `AddGmud` |
| Testes | [`RapidWiki.Tests/Gmuds/`](../RapidWiki.Backend/RapidWiki.Tests/Gmuds/): um caso que passa e um que falha para cada regra, além do fluxo de status, das permissões por setor e de gerente, das ocorrências, das correções e das ações exibidas (`GmudAcoes`) |

`Gmud` é o único ponto de mudança de status. Seus métodos (`Enviar`, `RegistrarValidacao`, `Cancelar`, `IniciarExecucao`, `EncerrarExecucao`, `RegistrarAvaliacao`, `AprovarEmergencial`, `Atualizar`, `RegistrarOcorrencia`) conferem o status atual, o usuário, os prazos e as regras antes de alterar a entidade. Os casos de uso não alteram o status diretamente. Ao editar, as listas filhas (setores, passos e comunicações) são substituídas pelos dados recebidos.

As operações que dependem de quem age recebem um [`AtorGmud`](../RapidWiki.Backend/RapidWiki.Domain/Gmuds/AtorGmud.cs): id, perfil `Editor`/`Admin` (da sessão), marca de gerente e departamentos (do cadastro). A aplicação monta o ator a cada requisição, então mudanças de departamento ou de marca no cadastro valem na hora; mudança de perfil vale no próximo login, como no resto da wiki.

O prazo de 10 dias para ocorrências é a constante `Gmud.PrazoOcorrenciasDias`.

As datas da GMUD são gravadas em UTC. O domínio trata datas sem fuso como UTC, e um conversor no mapeamento marca como UTC os valores lidos do MySQL, para que a API os serialize com o sufixo `Z`. O frontend deve enviar as datas em ISO 8601 com fuso e exibi-las no horário local.

O modelo de dados está em [Banco de dados](database.md#gmud).
