# GMUD — Gestão de Mudanças

A GMUD registra cada mudança em rede, infraestrutura, telefonia ou sistemas antes de ser executada: o que será feito, quais setores e clientes são afetados, o plano, o rollback, quem executa, quem valida e quem aprova. Depois da execução, ela guarda o resultado e as ocorrências percebidas nos dias seguintes. O objetivo é tirar o combinado da conversa, deixar o impacto visível para todos os departamentos e permitir medir a qualidade das mudanças.

O módulo é uma versão enxuta do briefing original de GMUD. Foram mantidos o fluxo com aprovação, a janela com deadline e ponto de não retorno, o plano com rollback, os validadores e a lista de comunicação. Ficaram de fora comitês, dupla aprovação, matriz de risco P × I, cadastros administráveis e prazos configuráveis.

## Situação da implementação

| Etapa | Conteúdo | Situação |
| --- | --- | --- |
| 1 | Domínio, regras de validação, testes, persistência e migration `AddGmud` | Concluída |
| 2 | Casos de uso e API (veja [API](api.md#gmud)), incluindo OK dos validadores, ocorrências e GMUD de correção | Concluída |
| 3 | Telas de lista, formulário e detalhe com aprovação | Pendente |
| 4 | Execução, encerramento, ocorrências e histórico na tela | Pendente |
| Depois | PDF, anexos, alerta de janelas sobrepostas, notificações por e-mail e indicadores | Fora do escopo atual |

## Papéis

| Papel | Quem é | Pode |
| --- | --- | --- |
| Solicitante | Usuário `Editor` ou `Admin` que criou a GMUD | Editar em Rascunho ou Aprovada, enviar, cancelar e excluir rascunho nunca enviado |
| Validador | Usuário da wiki escolhido para cada setor impactado | Dar **De acordo** ou **Não de acordo** com o plano antes da aprovação e operar a execução: iniciar, registrar passos e comunicações e concluir |
| Aprovador | Qualquer `Editor` ou `Admin`, exceto o solicitante | Aprovar (depois que todos os validadores estiverem de acordo), devolver para ajuste ou reprovar |
| Responsável técnico | Usuário da wiki escolhido na GMUD | Iniciar a execução, registrar passos e comunicações e concluir |
| Qualquer usuário | Todo usuário autenticado | Consultar todas as GMUDs e registrar ocorrências até 10 dias após a conclusão |

O responsável técnico costuma estar em campo. Por isso, os validadores também operam a execução no sistema. A auditoria deixa claro quem fez cada coisa: o histórico guarda o usuário e o **papel** (Solicitante, Aprovador, Responsável técnico ou Validador) de cada ação, e cada passo e comunicação guarda quem registrou e quando.

O perfil do aprovador (`Editor` ou `Admin`) e de quem cria GMUD é conferido pela API. O vínculo com a GMUD (solicitante, responsável técnico e validador) é conferido pelo domínio e resulta em `403` quando não confere.

## Fluxo de status

```mermaid
stateDiagram-v2
    [*] --> Rascunho
    Rascunho --> AguardandoAprovacao: Enviar (Normal)
    Rascunho --> EmExecucao: Iniciar execução (Emergencial)
    AguardandoAprovacao --> Aprovada: Aprovar (todos os validadores De acordo)
    AguardandoAprovacao --> Rascunho: Devolver (parecer)
    AguardandoAprovacao --> Reprovada: Reprovar (parecer)
    Aprovada --> AguardandoAprovacao: Editar
    Aprovada --> EmExecucao: Iniciar execução
    EmExecucao --> Concluida: Concluir
    Rascunho --> Cancelada: Cancelar (motivo)
    AguardandoAprovacao --> Cancelada: Cancelar (motivo)
    Aprovada --> Cancelada: Cancelar (motivo)
    Concluida --> [*]: 10 dias sem novas ocorrências
    Reprovada --> [*]
    Cancelada --> [*]
```

| Transição | Quem | Condição |
| --- | --- | --- |
| Rascunho → Aguardando aprovação | Solicitante | Tipo Normal; regras de envio sem erro. Gera o código no primeiro envio |
| Rascunho → Em execução | Responsável técnico ou validador | Tipo Emergencial; regras de envio sem erro. Gera o código e deixa a aprovação pendente |
| Aguardando aprovação → Aprovada | Editor ou Admin | A01 e A03 |
| Aguardando aprovação → Rascunho | Editor ou Admin | A01 e A02. O código é mantido e as posições dos validadores são zeradas |
| Aguardando aprovação → Reprovada | Editor ou Admin | A01 e A02 |
| Aprovada → Aguardando aprovação | Solicitante | Ao salvar alterações. Regras de envio sem erro; o tipo não pode mudar; a aprovação e as posições dos validadores são descartadas |
| Aprovada → Em execução | Responsável técnico ou validador | Registra o início real |
| Em execução → Concluída | Responsável técnico ou validador | Regras de encerramento sem erro. Registra a data de conclusão |
| Rascunho, Aguardando aprovação ou Aprovada → Cancelada | Solicitante | Motivo obrigatório |

### OK dos validadores

Enquanto a GMUD aguarda aprovação, o validador de cada setor registra **De acordo** ou **Não de acordo** com o plano. Não de acordo exige o motivo. O validador pode mudar de posição até a aprovação, e cada registro entra no histórico com o comentário.

O gestor só consegue aprovar quando **todos** os validadores estão De acordo (A03). Se algum estiver Não de acordo, o gestor lê o motivo e devolve a GMUD para ajuste. Devolver ou editar uma GMUD aprovada zera as posições, porque o plano mudou e os validadores precisam concordar de novo.

A GMUD **emergencial** é executada antes de qualquer aprovação. Enquanto estiver em execução ou concluída sem aprovador, ela aparece com aprovação pendente: os validadores registram o OK e depois qualquer `Editor` ou `Admin` que não seja o solicitante registra a aprovação posterior, também sujeita à A03.

### Ocorrências após a conclusão

Uma GMUD concluída aceita **ocorrências** por até **10 dias corridos** a partir da conclusão. Qualquer usuário autenticado registra uma ocorrência com o tipo (Problema, Impacto acima do previsto ou Outro), a descrição e, opcionalmente, o setor afetado. A ocorrência guarda quem registrou e quando e não pode ser editada nem excluída.

Não há status de tratamento: a ocorrência serve para medir a qualidade das mudanças. Muitas GMUDs concluídas com ocorrências indicam que o planejamento ou a execução precisam melhorar, e as descrições permitem analisar o porquê. O resultado registrado na conclusão não muda. Passados os 10 dias, a GMUD continua com o status Concluída, mas está encerrada definitivamente e não aceita mais ocorrências.

### GMUD de correção

Quando um problema exige uma nova mudança planejada, um `Editor` ou `Admin` cria uma **GMUD de correção** a partir de uma GMUD concluída. A nova GMUD passa pelo fluxo normal e guarda a referência à original; a original lista as correções. Só GMUDs concluídas podem ter correções, e o vínculo é definido na criação.

### Histórico e código

Toda transição, edição e posição de validador fica no histórico com usuário, papel, data e hora, status anterior, status novo e comentário (parecer, motivo ou posição).

O código segue o formato `GMUD-AAAA-NNNN`, sequencial dentro do ano no fuso `America/Sao_Paulo`, e só é atribuído no envio (ou no início da execução da emergencial). O índice único da coluna impede códigos repetidos; dois envios no mesmo instante podem fazer um deles falhar e precisar ser repetido. Um rascunho que nunca foi enviado não consome número e pode ser excluído. Depois do primeiro envio, a GMUD só pode ser cancelada.

## Campos

| Bloco | Campos |
| --- | --- |
| Identificação | Código, status e solicitante automáticos · título (até 120 caracteres) · tipo (Normal ou Emergencial) · GMUD de origem, quando for correção |
| Descrição | O que será feito · justificativa · equipamentos e sistemas afetados |
| Impacto | **Setores impactados**: departamento da wiki, tipo de impacto (Indisponível, Degradado, Sem impacto), descrição e validador · haverá indisponibilidade? e duração em minutos · impacta clientes? e quantidade estimada |
| Risco | Baixo, Médio ou Alto · mitigação |
| Janela | Início previsto · fim previsto · deadline (limite para tudo estar de volta, inclusive após rollback) · ponto de não retorno (último momento para decidir pelo rollback) · precisa de backup? com responsável e data/hora |
| Plano de execução | Passos ordenados com descrição e responsável (texto livre, aceita terceiros). Na execução: status (Feito, Pulado, Falhou), horário e usuário que registrou |
| Rollback | Critério de acionamento · tempo estimado em minutos · passos de rollback com a mesma estrutura do plano |
| Pessoas | Responsável técnico (usuário da wiki) e validador de cada setor (usuário da wiki) |
| Comunicação | Partes a comunicar: parte, contato, canal (E-mail, Telefone, WhatsApp, Chamado) e momento (Antes, Início, Fim, Rollback). Na execução: enviada, quando e por quem |
| Validação por setor | Posição do validador (De acordo, Não de acordo), motivo e data/hora |
| Aprovação | Aprovador, data/hora e parecer, registrados automaticamente |
| Encerramento | Início real (automático) · fim real · resultado (Sucesso, Sucesso com ressalvas, Revertida) · observações e lições aprendidas · data de conclusão (automática) |
| Ocorrências | Tipo, descrição, setor afetado (opcional), quem registrou e quando |

## Regras de validação

As regras ficam em [`GmudRegras`](../RapidWiki.Backend/RapidWiki.Domain/Gmuds/GmudRegras.cs), uma função por regra, e são executadas pelo domínio em cada transição. Cada regra devolve `Ok`, `Erro`, `Alerta` ou `NaoAplicavel` com a mensagem do que corrigir. Somente `Erro` bloqueia a transição. Quando uma transição é recusada, a lista completa de regras avaliadas acompanha o erro.

| Código | Etapa | Regra | Tipo |
| --- | --- | --- | --- |
| E01 | Envio | Título, o que será feito, justificativa e equipamentos e sistemas afetados preenchidos | Bloqueio |
| E02 | Envio | Pelo menos um setor impactado, sem repetição; descrição obrigatória para setor indisponível ou degradado | Bloqueio |
| E03 | Envio | Indisponibilidade exige duração; impacto em clientes exige quantidade | Bloqueio |
| E04 | Envio | Início < fim ≤ deadline, todos preenchidos | Bloqueio |
| E05 | Envio | Risco Alto exige ponto de não retorno; o ponto fica entre início e deadline; ponto + tempo de rollback ≤ deadline | Bloqueio |
| E06 | Envio | Com backup: responsável e data/hora, antes do início | Bloqueio |
| E07 | Envio | Pelo menos um passo de execução; todo passo com descrição e responsável | Bloqueio |
| E08 | Envio | Risco Médio ou Alto exige mitigação, critério de rollback, tempo de rollback e pelo menos um passo de rollback; passos de rollback sempre completos | Bloqueio |
| E09 | Envio | Responsável técnico definido; validador em todo setor; o responsável técnico não é validador na mesma GMUD | Bloqueio |
| E10 | Envio | Toda comunicação com parte, canal e momento; impacto em clientes exige pelo menos uma comunicação | Bloqueio |
| A01 | Aprovação | O solicitante não aprova, devolve nem reprova a própria GMUD | Bloqueio |
| A02 | Aprovação | Parecer obrigatório ao devolver ou reprovar | Bloqueio |
| A03 | Aprovação | Todos os validadores De acordo; nenhum Não de acordo | Bloqueio |
| F01 | Encerramento | Fim real e resultado preenchidos; fim real depois do início real; observações quando o resultado não for Sucesso | Bloqueio |
| F02 | Encerramento | Todo passo de execução com status; se revertida, todo passo de rollback também | Bloqueio |
| F03 | Encerramento | Comunicações previstas marcadas como enviadas (as de momento Rollback só contam se a GMUD foi revertida) | Alerta |

A E09 vale dentro de cada GMUD: quem executa não valida o próprio trabalho. A mesma pessoa pode ser validadora em qualquer outra GMUD, solicitada por alguém do mesmo setor ou de outro. Não há restrição por departamento.

Outras recusas geram `GmudOperacaoInvalidaException`: status incompatível com a operação, título acima de 120 caracteres, motivo de cancelamento vazio, Não de acordo sem motivo, ocorrência sem descrição ou fora do prazo e correção de GMUD não concluída.

## Código e persistência

| Camada | Onde |
| --- | --- |
| Domain | [`Entities/Gmud.cs`](../RapidWiki.Backend/RapidWiki.Domain/Entities/Gmud.cs) e entidades filhas `GmudSetorImpactado`, `GmudPasso`, `GmudComunicacao`, `GmudHistorico` e `GmudOcorrencia`; enums em [`Enums/GmudEnums.cs`](../RapidWiki.Backend/RapidWiki.Domain/Enums/GmudEnums.cs); regras, ações por usuário, dados de entrada e exceções em [`Gmuds/`](../RapidWiki.Backend/RapidWiki.Domain/Gmuds/) |
| Application | Casos de uso em [`Gmud/`](../RapidWiki.Backend/RapidWiki.Application/Gmud/), contrato do formulário em `GmudFormulario` e detalhe em `GmudMapper` |
| Api | [`GmudController`](../RapidWiki.Backend/RapidWiki.Api/Controllers/GmudController.cs) e [`GmudExceptionHandler`](../RapidWiki.Backend/RapidWiki.Api/ExceptionHandlers/GmudExceptionHandler.cs) |
| Infrastructure | [`GmudRepository`](../RapidWiki.Backend/RapidWiki.Infrastructure/Persistence/Repositories/GmudRepository.cs), mapeamento em `ConfigurarGmud` no [`RapidWikiDbContext`](../RapidWiki.Backend/RapidWiki.Infrastructure/Persistence/RapidWikiDbContext.cs) e migration `AddGmud` |
| Testes | [`RapidWiki.Tests/Gmuds/`](../RapidWiki.Backend/RapidWiki.Tests/Gmuds/): um caso que passa e um que falha para cada regra, além do fluxo de status, das permissões, das ocorrências, das correções e das ações exibidas (`GmudAcoes`) |

`Gmud` é o único ponto de mudança de status. Seus métodos (`Enviar`, `RegistrarValidacao`, `Aprovar`, `Devolver`, `Reprovar`, `Cancelar`, `IniciarExecucao`, `Concluir`, `Atualizar`, `RegistrarOcorrencia`) conferem o status atual, o usuário, os prazos e as regras antes de alterar a entidade. Os casos de uso não alteram o status diretamente. Ao editar, as listas filhas (setores, passos e comunicações) são substituídas pelos dados recebidos.

O prazo de 10 dias para ocorrências é a constante `Gmud.PrazoOcorrenciasDias`.

As datas da GMUD são gravadas em UTC. O domínio trata datas sem fuso como UTC, e um conversor no mapeamento marca como UTC os valores lidos do MySQL, para que a API os serialize com o sufixo `Z`. O frontend deve enviar as datas em ISO 8601 com fuso e exibi-las no horário local.

O modelo de dados está em [Banco de dados](database.md#gmud).
