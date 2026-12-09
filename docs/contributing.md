# Contribuição

Antes de começar, leia o [README](../README.md), o [AGENTS.md](../AGENTS.md) e os guias pertinentes à tarefa. Consulte o [guia de ambiente local](development.md) para configurar as ferramentas e o [mapa de arquitetura](architecture.md) para identificar as camadas afetadas. As decisões de negócio e as mudanças arquiteturais relevantes passam pelo proprietário do projeto.

## Branches e revisão

`main` é a branch padrão no GitHub e a linha de produção. `dev` é a branch de desenvolvimento e a base de todas as tarefas. Ambas são protegidas e só recebem alterações por Pull Request. É proibido fazer push direto para `main` ou `dev`.

Use uma branch e uma worktree por tarefa, com um único objetivo por PR.

| Branch | Uso |
| --- | --- |
| `feature/*` | Novas funcionalidades |
| `fix/*` | Correções |
| `refactor/*` | Refatorações |

Para uma tarefa de documentação com branch indicada na solicitação, use o nome autorizado, como `docs/<assunto>`.

Gabriel Ramos é o mantenedor responsável por revisar, aprovar e integrar os PRs. Seu bypass administrativo é restrito a operações via Pull Request. Os demais colaboradores devem submeter suas alterações à revisão do mantenedor.

## Criar e usar uma worktree

No checkout principal, confira o estado do Git e preserve o trabalho local antes de trocar de branch. Atualize a `dev` com avanço rápido (`--ff-only`). Se a atualização falhar, resolva a causa antes de criar a worktree.

```powershell
git status --short --branch
git switch dev
git pull --ff-only origin dev
git worktree add -b feature/favoritos ../RapidWiki-favoritos dev
git worktree list
```

Abra a pasta da tarefa no editor ou agente de sua preferência. O exemplo abaixo usa o VS Code.

```powershell
cd ../RapidWiki-favoritos
code .
git status --short --branch
```

Se a mudança afetar um contrato HTTP, confira o controller, o DTO ou request e o serviço consumidor. Siga as convenções do código vizinho e as instruções do [backend](../RapidWiki.Backend/AGENTS.md) e do [frontend](../RapidWiki.Frontend/AGENTS.md). Registre os impactos e atualize os guias pertinentes quando mudar contratos, autenticação ou persistência.

Revise o diff e execute verificações proporcionais à mudança. Em tarefas documentais, confira conteúdo, links, exemplos e diagramas. Quando o código afetar a produção, gere e confira os artefatos conforme o [guia de publicação](deployment.md). Versione `dist/` e `publish/` com a entrega e transfira o driver Linux x64 do Playwright separadamente.

## Enviar a tarefa para revisão

Na worktree, adicione os arquivos da tarefa ao índice, confira o conteúdo do commit e publique a branch. Prefira mensagens curtas e descritivas, com prefixo e escopo quando ajudarem, como `docs(api): atualiza contratos de procedimentos`.

```powershell
git status --short
git diff
git add -- RapidWiki.Frontend/src/
git diff --cached
git commit -m "feat: adiciona favoritos"
git push -u origin feature/favoritos
```

Ajuste o caminho de `git add` aos arquivos da sua tarefa. No GitHub, abra o PR da branch da tarefa para `dev` e descreva o objetivo, as mudanças, as verificações e as pendências. Gabriel Ramos faz a integração por **Squash Merge** após a revisão e aprovação.

## Remover a worktree

Depois que o PR for integrado, confirme que a worktree está limpa. No exemplo, o primeiro comando é executado na pasta da tarefa. Os demais voltam ao checkout principal, atualizam a `dev` e removem a worktree.

```powershell
git status --short
cd ../RapidWiki
git switch dev
git pull --ff-only origin dev
git worktree remove ../RapidWiki-favoritos
git worktree list
```

Se houver alterações locais ou a remoção falhar, confira o estado da worktree e preserve os arquivos antes de tentar de novo.

## Promover uma versão para produção

Quando a `dev` estiver pronta para uma nova versão, abra um PR de `dev` para `main`. Após revisar e aprovar o PR, Gabriel Ramos integra a versão por **Merge Commit**. Siga o [guia de publicação](deployment.md) para os procedimentos de produção.

## Trabalho com agentes de IA

Ao delegar uma tarefa, informe contexto, objetivo, critérios de aceitação, limites e verificações esperadas. Aponte o [AGENTS.md](../AGENTS.md) e os guias pertinentes. Para Claude Code, a entrada é [CLAUDE.md](../CLAUDE.md). Use exemplos sintéticos e preserve dados e configurações sensíveis.

O colaborador revisa o diff gerado antes de submetê-lo, incluindo a integração com o fluxo real, os contratos, as permissões, o impacto nos dados e as verificações. Operações Git e de produção por agentes seguem as autorizações descritas no [AGENTS.md](../AGENTS.md).
