# Frontend

A SPA usa React 19, TypeScript 6, Vite 8, React Router 7, Axios e Tiptap 3. O [package.json](../RapidWiki.Frontend/package.json) declara os intervalos de dependências. O [package-lock.json](../RapidWiki.Frontend/package-lock.json) resolve React 19.2.8, TypeScript 6.0.3, Vite 8.2.2, React Router 7.18.3, Axios 1.20.0 e Tiptap React 3.31.3.

## Organização e estado

| Caminho em `RapidWiki.Frontend/` | Responsabilidade |
| --- | --- |
| `src/main.tsx`, `src/App.tsx` | Montagem da SPA, providers de autenticação e tema e integração do roteador |
| `src/routes/` | Árvore de rotas, layout e guarda de sessão |
| `src/pages/` | Telas, estado de carregamento e erro, filtros, paginação e formulários |
| `src/components/` | Layout, navegação, componentes compartilhados e extensões e controles do Tiptap |
| `src/hooks/`, `src/contexts/` | Hooks reutilizáveis, sessão e tema |
| `src/api/`, `src/services/`, `src/types/` | Cliente Axios, operações por domínio e tipos usados nas telas |
| `src/lib/` | Utilitários do editor, processamento de conteúdo e upload de imagens |
| `src/styles/`, `public/`, `tests/` | Estilos e variáveis globais, recursos públicos e regressões de conteúdo |

Sessão e tema usam React Context. Estado de tela e formulário usa hooks locais. O tema é salvo em `localStorage` e aplicado pela implementação em `ThemeContext.tsx`. A sessão usa cookie e é reconstituída chamando `GET /auth/me` pela base da API. Veja [Autenticação](authentication.md).

## Rotas

| Caminho | Tela |
| --- | --- |
| `/login`, `/change-password` | Entrada e troca de senha |
| `/` | Início |
| `/departments/:departmentId`, `/departments/:departmentId/procedures` | Procedimentos do departamento |
| `/procedures/:procedureId`, `/procedures/:procedureId/edit`, `/procedures/new` | Leitura, edição e criação |
| `/drafts`, `/procedures/drafts` | Rascunhos |
| `/departments/:departmentId/arquivos`, `/arquivos/novo` | Lista de arquivos e envio |
| `/documentation-standard` | Página do padrão de documentação |
| `/admin` | Administração de usuários e departamentos |

`ProtectedRoute` envolve o layout principal e decide entre tela de carregamento, login, troca de senha ou rota interna. A sidebar e telas de escrita usam o perfil para apresentar ações. As permissões efetivas vêm da API.

## Integração HTTP

[api.ts](../RapidWiki.Frontend/src/api/api.ts) cria uma instância Axios com `VITE_API_URL` e `withCredentials: true`. Os serviços conhecem os nomes dos campos da API e os adaptam para os modelos da interface, como `titulo` para `title` e `deveAlterarSenha` para `mustChangePassword`. Listagens paginadas interpretam `items`, `page`, `pageSize` e `totalItems`. Formulários de arquivos enviam `FormData` e downloads usam resposta binária. Confira as [rotas e contratos](api.md) ao alterar serviços.

## Editor, imagens e visualização

- O `SimpleEditor` usa Tiptap e extensões de formatação, listas, tabelas, links e imagens. A edição grava `JSON.stringify(editor.getJSON())` no campo de conteúdo e carrega JSON existente ou Markdown legado.
- A página `Procedure` lê JSON usando um editor Tiptap de leitura e renderiza o fallback Markdown com React Markdown e `remark-gfm`.
- O upload valida o arquivo, envia ao endpoint de imagem, recompõe a URL com a base da API e verifica o carregamento da imagem antes de inseri-la. Nós `imageUpload` representam uploads temporários. O formulário bloqueia o salvamento com upload pendente e a leitura remove placeholders legados.
- `ProcedureForm` usa `useBlocker` e `beforeunload` para proteger edições não salvas. Visualização e formulário usam endpoints diferentes para que uma revisão de publicado apareça na edição mantendo a versão publicada na tela de leitura dos usuários autorizados.

## Estilos e build

Páginas e componentes usam CSS Modules, com base e variáveis em `src/styles/`. O editor também usa SCSS modularizado por componente, extensão e nó. `vite.config.ts` carrega o plugin React e resolve `@` para `src/`.

`npm run build` executa `tsc -b && vite build` e produz `dist/`. `npm run lint` executa ESLint, e `npm run preview` serve o build localmente. Use [Desenvolvimento](development.md) para ambiente e comandos e [Publicação](deployment.md) para a integração de produção.
