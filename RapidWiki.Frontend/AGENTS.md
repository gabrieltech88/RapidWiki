# AGENTS.md — RapidWiki Frontend

Siga as [instruções da raiz](../AGENTS.md). Consulte [Frontend](../docs/frontend.md), [API](../docs/api.md) e [Autenticação](../docs/authentication.md) conforme o impacto.

## Organização e implementação

- Use `src/pages/` para telas, `src/components/` para peças reutilizáveis, `src/hooks/` e `src/contexts/` para estado compartilhado conforme os exemplos existentes. Cadastre rotas em `src/routes/router.tsx`.
- Siga componentes funcionais e as regras dos hooks. Use PascalCase em componentes e tipos, `use…` em hooks e camelCase em funções e variáveis. Prefira tipos explícitos a `any`, coerções ou supressões.
- Use `src/services/` para operações HTTP e adapte o contrato aos tipos de `src/types/`. Use a instância Axios de `src/api/api.ts` e preserve `withCredentials`. Compare com o backend antes de alterar endpoints, payloads ou interpretação de erros.
- Preserve o fluxo de `AuthProvider`, `useAuth` e `ProtectedRoute`. Respeite os controles de perfil da interface e trate a API como autoridade sobre operações protegidas.
- Reaproveite componentes e estilos. Preserve identidade visual, tokens de tema, tipografia, espaçamento, responsividade, foco visível e navegação por teclado. Use CSS Modules e SCSS conforme a convenção da área. Alterações de design exigem solicitação.
- Cubra carregamento, erro, lista vazia e feedback de escrita. Confirme ações destrutivas e proteja alterações pendentes quando aplicável. Evite estado redundante, requisições duplicadas e efeitos suscetíveis a respostas fora de ordem.

- Use `useToast` para o resultado de ações explícitas e `getOperationError` para interpretar falhas HTTP e cancelamentos. Preserve validações, carregamentos e confirmações. Agrupe o resultado de envios em lote. Consulte [Notificações](../docs/frontend.md#notificações).

## Editor e visualização

- Examine o `SimpleEditor`, a visualização em `Procedure` e as extensões Tiptap antes de mudar o editor. Preserve JSON existente, leitura de Markdown legado, imagens, tabelas, formatação e links para anexos.
- Confira a ida e volta entre edição, serialização e leitura, inclusive carregamento assíncrono, falhas de upload, perda de conexão e mudanças sem salvar. Preserve a proteção contra nós temporários de upload em conteúdo persistido.
- Mude o editor ou o formato persistido somente com autorização.

## Comandos

Execute os comandos pertinentes dentro de `RapidWiki.Frontend/`.

```powershell
npm ci
npm run dev -- --port 5173 --strictPort
npm run lint
npm run build
node --test tests/procedure-content.test.mjs
```

Para mudanças no código-fonte do frontend que afetem a produção, gere o build com `VITE_API_URL=/app/v1` conforme o [guia de publicação](../docs/deployment.md). Preserve as demais variáveis, confira a origem do build e versione o `dist/` correspondente à entrega. Mudanças documentais dispensam novo build.
