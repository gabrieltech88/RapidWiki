# Contribuição

O monorepo concentra a [solução .NET](../RapidWiki.Backend/) e a [SPA](../RapidWiki.Frontend/). Uma mudança de contrato deve considerar o controller, o DTO ou request e o serviço consumidor. As decisões de negócio e as mudanças arquiteturais relevantes passam pelo proprietário do projeto.

## Branches e Pull Requests

`main` é a linha de produção e a branch padrão no GitHub. `dev` é a referência de desenvolvimento. Mudanças de branch, criação de branches, commits, pushes, abertura de PRs e merges por agentes exigem autorização, conforme o [AGENTS.md](../AGENTS.md).

Fluxo recomendado para uma contribuição autorizada

1. Confira a branch e o trabalho local. Use `dev` como base para a branch da tarefa.
2. Escolha um nome curto, como `feature/<assunto>`, `fix/<assunto>` ou `docs/<assunto>`, de acordo com o trabalho.
3. Mantenha as mudanças focadas e revise o diff. Para contrato, autenticação ou persistência, registre impactos e atualize o guia correspondente.
4. Abra o PR para `dev` com objetivo, mudanças, validações e itens pendentes. A promoção de `dev` para `main` depende de revisão e autorização.
5. Gere e confira artefatos quando o código afetar produção, conforme o [guia de publicação](deployment.md).

Em consulta pública ao GitHub em 9 de dezembro de 2026, `main` e `dev` apareceram como não protegidas e sem regras ativas visíveis para essas branches. A consulta pública não confirma configurações administrativas como os métodos de merge habilitados. As convenções de branches e revisão acima são orientações do projeto. [Repositório oficial](https://github.com/gabrieltech88/RapidWiki)

## Convenções de commits e código

O histórico usa tanto mensagens descritivas quanto prefixos como `docs:`, `fix:` e `build:`. Recomenda-se assunto curto que descreva a mudança, com escopo opcional, como `docs(api): atualiza contratos de procedimentos`.

Siga as convenções do código vizinho. No backend, respeite a direção das dependências, mantenha regras no domínio ou no handler conforme a responsabilidade e preserve códigos HTTP e filtros de acesso. No frontend, reutilize componentes e serviços, mantenha os tipos e trate carregamento, estados vazios e erros. Consulte as instruções do [backend](../RapidWiki.Backend/AGENTS.md) e do [frontend](../RapidWiki.Frontend/AGENTS.md).

## Primeira contribuição

1. Leia o [README](../README.md) e prepare o [ambiente local](development.md).
2. Identifique as camadas afetadas no [mapa de arquitetura](architecture.md). Use o guia da área para seguir o fluxo real.
3. Rode verificações proporcionais e registre o resultado. Uma alteração de documentação pede revisão de conteúdo, links, exemplos e diagramas.

## Trabalho com agentes de IA

Ao delegar uma tarefa, inclua contexto, objetivo, critérios de aceitação, limites do escopo e verificações esperadas. Aponte o [AGENTS.md](../AGENTS.md) e os guias pertinentes. Para Claude Code, a entrada é [CLAUDE.md](../CLAUDE.md). Use exemplos sintéticos e preserve dados e configurações sensíveis.

O desenvolvedor responde pelo diff gerado. Revise a integração com o fluxo real, a compatibilidade dos contratos, permissões, impacto nos dados e a evidência de validação. Confirme as operações Git e de produção antes de autorizá-las.
