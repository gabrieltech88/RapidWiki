# AGENTS.md — RapidWiki

## Contexto do projeto

A RapidWiki é a wiki interna da Rapid Fibra para conhecimento, procedimentos e arquivos por departamento. O proprietário define regras de negócio, requisitos e prioridades, aprova mudanças arquiteturais relevantes e revisa as implementações.

| Caminho | Responsabilidade |
| --- | --- |
| [RapidWiki.Backend/](RapidWiki.Backend/) | API ASP.NET Core em .NET 10, casos de uso com MediatR, entidades de domínio e infraestrutura de Identity, EF Core/MySQL e armazenamento |
| [RapidWiki.Frontend/](RapidWiki.Frontend/) | SPA React e TypeScript com Vite, React Router, Axios e editor Tiptap |
| [docs/](docs/) | Referência técnica, de desenvolvimento e de publicação |

## Documentação de referência

Leia o `AGENTS.md` do [backend](RapidWiki.Backend/AGENTS.md) ou do [frontend](RapidWiki.Frontend/AGENTS.md) antes de trabalhar nesses projetos. Consulte apenas os guias pertinentes à tarefa.

| Tarefa | Guia |
| --- | --- |
| Arquitetura e dependências entre camadas | [Arquitetura](docs/architecture.md) |
| Casos de uso e serviços .NET | [Backend](docs/backend.md) |
| Páginas, componentes ou editor | [Frontend](docs/frontend.md) |
| Persistência, entidades ou migrations | [Banco de dados](docs/database.md) |
| Gestão de mudanças (GMUD) | [GMUD](docs/gmud.md) |
| Endpoints e contratos | [API](docs/api.md) |
| Login, sessão ou permissões | [Autenticação](docs/authentication.md) |
| Ambiente local | [Desenvolvimento](docs/development.md) |
| Artefatos e produção | [Publicação](docs/deployment.md) |
| Git e revisão | [Contribuição](docs/contributing.md) |

## Fluxo de trabalho

1. Identifique o objetivo e os critérios da solicitação.
2. Verifique a branch, o estado do Git e as instruções aplicáveis.
3. Investigue o fluxo no código e identifique as camadas e os contratos afetados. Para API e consumo HTTP, leia os dois projetos.
4. Implemente o escopo solicitado usando os padrões existentes.
5. Revise as mudanças, corrija regressões introduzidas e execute verificações proporcionais.
6. Atualize os guias pertinentes quando mudar comportamento, arquitetura, contratos ou procedimentos.
7. Entregue em português um resumo dos arquivos, decisões, causa raiz de bugs corrigidos, verificações e pendências.

## Diretrizes de engenharia

- Preserve os limites entre camadas. Reutilize abstrações, serviços e componentes quando servirem ao caso.
- Prefira código legível e simples. Evite duplicação, abstrações prematuras e padrões novos sem justificativa.
- Justifique dependências novas e obtenha autorização para substituir tecnologias ou bibliotecas adotadas.
- Confira consumidores de endpoints e DTOs. Trate mudanças de contrato como parte explícita da tarefa.
- Investigue a causa raiz antes de corrigir. Explique as limitações de soluções paliativas e preserve as regras de negócio comprovadas pelo projeto.

## Autonomia e escopo

- Prossiga com decisões reversíveis quando o objetivo estiver claro. Peça esclarecimento diante de uma decisão relevante de negócio ou arquitetura sem respaldo no contexto.
- Mantenha funcionalidades adicionais e refatorações paralelas fora da tarefa.
- Obtenha autorização antes de operações destrutivas ou mudanças irreversíveis.

## Git e colaboração

- Siga o [fluxo oficial de desenvolvimento](docs/contributing.md). Use uma worktree por tarefa a partir da `dev` atualizada e submeta as mudanças à revisão do mantenedor.
- Trocar ou criar branches, criar commits, fazer push, abrir PRs e efetuar merges exigem solicitação ou autorização.
- Preserve alterações locais, inclusive arquivos ainda não rastreados. Preserve o histórico e evite operações destrutivas. Force push é proibido.

## Segurança e produção

- Proteja credenciais, arquivos de configuração sensíveis e dados internos. Use exemplos fictícios e mantenha segredos fora do Git.
- Preserve os controles de autenticação e autorização, inclusive filtros de acesso na API.
- Acesso ou modificação de produção, migrations em produção e deploy exigem autorização explícita. Mantenha configurações operacionais sensíveis fora de alterações que não as envolvam.

## Testes e validações

- Selecione build, lint e testes existentes conforme o risco e o escopo. Priorize regressões ao corrigir bugs e preserve o propósito dos testes.
- Evite repetir verificações sem necessidade ou criar suítes amplas por iniciativa própria.
- Informe quais verificações rodaram, os resultados e o que ficou pendente. Para tarefas documentais, valide referências, exemplos e sintaxe.
