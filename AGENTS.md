# AGENTS.md — RapidWiki

A RapidWiki é uma aplicação interna da Rapid Fibra para documentação, conhecimento e procedimentos. O monorepo reúne o backend em `RapidWiki.Backend/` e o frontend em `RapidWiki.Frontend/`. Consulte o `AGENTS.md` do projeto em que for trabalhar.

## Escopo e Git

- O proprietário define regras de negócio, requisitos e prioridades, aprova mudanças arquiteturais relevantes e revisa as implementações.
- Trabalhe em `dev` por padrão. Mudanças de branch, criação de branches, commits, pushes e merges exigem autorização. Preserve `main` como branch de produção.
- Verifique a branch e o estado do Git antes de modificar arquivos. Preserve o trabalho local e evite operações destrutivas.
- Investigue bugs, implemente o que foi solicitado, mantenha a qualidade do código e comunique os problemas técnicos encontrados.

## Desenvolvimento

- Analise o fluxo e identifique a causa raiz antes de corrigir um bug. Se a tarefa envolver a API ou seu consumo, verifique os dois projetos.
- Respeite a arquitetura e as convenções existentes. Reutilize os serviços e componentes, evite duplicação e mantenha as soluções legíveis.
- Justifique novas dependências e mantenha refatorações dentro do escopo da tarefa.
- Proteja credenciais e configurações sensíveis. Preserve os controles de autenticação e autorização.

## Validação e entrega

- Execute o build, as verificações existentes e os testes aplicáveis ao escopo. Priorize testes de regressão ao corrigir bugs.
- Revise as mudanças e corrija os erros introduzidos. Preserve o propósito dos testes existentes.
- Informe em português as alterações, os arquivos envolvidos, as decisões técnicas, a causa raiz de bugs corrigidos, os resultados e as pendências. Identifique quais verificações puderam ser executadas.
- Consulte as instruções específicas de build e publicação nos diretórios de cada projeto.
