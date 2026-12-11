# Frontend

A SPA usa React 19, TypeScript 6, Vite 8, React Router 7, Axios e Tiptap 3. O [package.json](../RapidWiki.Frontend/package.json) declara os intervalos de dependências. O [package-lock.json](../RapidWiki.Frontend/package-lock.json) resolve React 19.2.8, TypeScript 6.0.3, Vite 8.2.2, React Router 7.18.3, Axios 1.20.0 e Tiptap React 3.31.3.

## Organização e estado

| Caminho em `RapidWiki.Frontend/` | Responsabilidade |
| --- | --- |
| `src/main.tsx`, `src/App.tsx` | Montagem da SPA, providers de autenticação e tema e integração do roteador |
| `src/routes/` | Árvore de rotas, layout e guarda de sessão |
| `src/pages/` | Telas, estado de carregamento e erro, filtros, paginação e formulários |
| `src/components/` | Layout, navegação, componentes compartilhados e extensões e controles do Tiptap |
| `src/hooks/`, `src/contexts/` | Hooks reutilizáveis, sessão, tema e favoritos |
| `src/api/`, `src/services/`, `src/types/` | Cliente Axios, operações por domínio e tipos usados nas telas |
| `src/lib/` | Utilitários do editor, processamento de conteúdo e upload de imagens |
| `src/styles/`, `public/`, `tests/` | Estilos e variáveis globais, recursos públicos e regressões de conteúdo |

Sessão e tema usam React Context. Estado de tela e formulário usa hooks locais. O tema é salvo em `localStorage` e aplicado pelo `ThemeProvider.tsx`. A sessão usa cookie e é reconstituída chamando `GET /auth/me` pela base da API. Veja [Autenticação](authentication.md).

## Rotas

| Caminho | Tela |
| --- | --- |
| `/login`, `/change-password` | Entrada e troca de senha |
| `/` | Início |
| `/departments` | Catálogo de departamentos acessíveis, com pesquisa por nome e filtros Todos e Favoritos |
| `/departments/:departmentId`, `/departments/:departmentId/procedures` | Procedimentos do departamento |
| `/procedures/:procedureId`, `/procedures/:procedureId/edit`, `/procedures/new` | Leitura, edição e criação |
| `/drafts`, `/procedures/drafts` | Rascunhos |
| `/departments/:departmentId/arquivos`, `/arquivos/novo` | Lista de arquivos e envio |
| `/documentation-standard` | Página do padrão de documentação |
| `/admin` | Administração de usuários e departamentos |
| `/gmuds` | Lista de GMUDs com busca e filtros por status, tipo, setor e período |
| `/gmuds/nova`, `/gmuds/nova?origem=:id` | Nova GMUD e GMUD de correção (`Editor` e `Admin`) |
| `/gmuds/:gmudId`, `/gmuds/:gmudId/editar` | Detalhe com aprovação, execução, conclusão, ocorrências e histórico; edição |

`ProtectedRoute` envolve o layout principal e decide entre tela de carregamento, login, troca de senha ou rota interna. A sidebar e telas de escrita usam o perfil para apresentar ações. As permissões efetivas vêm da API.

## Navegação e favoritos

A Sidebar reúne Acesso rápido, GMUD, Favoritos, Gerenciamento para administradores e o menu de conta com tema e logout. A seção GMUD mostra **Nova GMUD** para `Editor` e `Admin` e **GMUDs** para todos. No desktop, a Sidebar pode ser recolhida para uma barra de ícones. Em telas menores, abre como um painel modal. Os favoritos podem ser recolhidos e têm rolagem própria. Cada departamento favorito oferece atalhos para as rotas de procedimentos e arquivos.

Em Favoritos, o título e os departamentos usam cores neutras. Os chevrons indicam a expansão e o azul identifica apenas o atalho de Procedimentos ou Arquivos da página ativa.

O catálogo usa a listagem de departamentos acessíveis da API. `DepartmentFavoritesProvider` é montado no layout protegido com a chave da conta autenticada e consulta os favoritos da sessão. Após a confirmação da API, atualiza a estrela no catálogo e os atalhos da Sidebar usando o mesmo estado. Logout e troca de conta descartam esse estado. A preferência fica no MySQL e é recuperada ao iniciar outra sessão.

O catálogo usa `useToast` para informar o sucesso ou a falha ao favoritar ou desfavoritar. O `ToastProvider` do layout protegido suporta sucesso, erro, informação e aviso. As notificações aparecem no canto inferior direito e fecham em cerca de quatro segundos ou pelo botão de fechar.

## Integração HTTP

[api.ts](../RapidWiki.Frontend/src/api/api.ts) cria uma instância Axios com `VITE_API_URL` e `withCredentials: true`. Os serviços conhecem os nomes dos campos da API e os adaptam para os modelos da interface, como `titulo` para `title` e `deveAlterarSenha` para `mustChangePassword`. Listagens paginadas interpretam `items`, `page`, `pageSize` e `totalItems`. Formulários de arquivos enviam `FormData` e downloads usam resposta binária. Confira as [rotas e contratos](api.md) ao alterar serviços.

## GMUD

As telas ficam em `src/pages/Gmud/`: `GmudList`, `GmudForm` e `GmudDetail`, com estilos compartilhados em `Gmud.module.css` e peças comuns (selos de status e lista de regras) em `GmudParts.tsx`. O serviço é [`gmudService.ts`](../RapidWiki.Frontend/src/services/gmudService.ts), os tipos estão em `src/types/Gmud.ts` e os rótulos e conversões de data em `src/lib/gmud.ts`. Os tipos mantêm os nomes de campo da API, porque o módulo inteiro usa o vocabulário do processo. O fluxo e as regras estão no [guia de GMUD](gmud.md).

- **Lista:** os filtros ficam na URL (`search`, `status`, `tipo`, `ambiente`, `de`, `ate` e `page`), e a busca é aplicada após uma pausa na digitação. O período usa o dia local inteiro. O filtro de ambiente usa a lista de `get_ambientes`, e cada item mostra os ambientes afetados.
- **Formulário:** organizado nos blocos do processo, com listas de passos e comunicações que permitem incluir, remover e reordenar itens. Prioridade fica ao lado do tipo; protocolos IXC são incluídos um a um (Enter ou **Adicionar**) e aparecem como etiquetas removíveis; os ambientes afetados são caixas de seleção carregadas de `get_ambientes`. No impacto, a duração da indisponibilidade é escolhida em horas, em blocos de 30 minutos, e **Pode impactar clientes** abre a quantidade e a observação. No bloco **Equipe responsável**, executores e validadores são escolhidos numa lista e viram etiquetas removíveis; a lista de validadores mostra só `Admin` e `Editor` (`gestor` em `get_usuarios`) e deixa de fora o solicitante, o responsável técnico e os executores. O mesmo bloco tem o campo de recursos necessários para implementação. O risco tem nível, risco da execução e risco da não implementação. A janela tem a data alternativa (backup) e o backup de dados. A descrição de cada passo é uma caixa de texto que cresce com o conteúdo. Salvar não envia a GMUD; o envio fica no detalhe, que mostra as pendências. As datas usam `datetime-local` no fuso do navegador e são enviadas em ISO UTC. Ao editar uma GMUD aprovada, a tela avisa que ela volta para a validação. A GMUD de correção copia da original prioridade, protocolos, ambientes, impacto, equipe responsável e comunicação. Alterações não salvas são protegidas como no formulário de procedimentos.
- **Detalhe:** os botões dependem de `acoes`, calculado pela API para o usuário da sessão. O painel de regras mostra, conforme o status, as pendências de envio, a validação (V01), as condições para encerrar a execução ou as de conclusão (C01, C02). Uma transição recusada com `422` lista as regras pendentes. O bloco **Validadores** destaca quem ainda não deu o De acordo ou não comentou a execução e tem a tabela com a coluna **Validação do plano** (só na GMUD normal) e a coluna **Comentário da execução**, depois do encerramento, com a data de cada registro. Os botões De acordo, Não de acordo, Execução sem ressalvas e Execução com ressalvas ficam na barra de ações, só para o validador. A descrição dos passos preserva as quebras de linha. Quem opera a execução altera o status dos passos e marca as comunicações enviadas na própria tabela. Encerrar a execução, aprovar como gerente (emergencial), cancelar, iniciar a execução, validar, comentar e registrar ocorrência abrem um diálogo que exige o texto quando a regra pede. A lista e o detalhe mostram selos de status, tipo, prioridade, risco e **Aguardando gerente** na emergencial pendente. O histórico aparece do mais recente para o mais antigo, com o papel de cada pessoa.
- **Administração:** o modal de usuário tem a caixa **Gerente (aprova GMUD emergencial)**, e a lista mostra "· Gerente" ao lado do perfil.

## Editor, imagens e visualização

- O `SimpleEditor` usa Tiptap e extensões de formatação, listas, tabelas, links e imagens. A edição grava `JSON.stringify(editor.getJSON())` no campo de conteúdo e carrega JSON existente ou Markdown legado.
- A página `Procedure` renderiza o JSON com o schema do Tiptap em HTML estático. O navegador controla a seleção e a cópia nativas, inclusive dentro de tabelas e blocos de código. O fallback Markdown usa React Markdown e `remark-gfm`. Nos dois formatos, o botão **Copiar código** envia o texto integral do bloco para a área de transferência e informa o resultado pelo toast.
- No editor, selecione a imagem para exibir as oito alças. As alças centrais ajustam um único eixo. Os cantos preservam a proporção original, com ajuste livre ao segurar Shift. A largura fica limitada à área de edição. Ao soltar a alça, a edição grava `width` e `height` em pixels nos atributos existentes do nó `image`. O arquivo armazenado e o alinhamento permanecem intactos. Imagens antigas sem dimensões usam o tamanho natural limitado pela área disponível. A leitura e o QuestPDF reaproveitam as dimensões salvas dentro dos respectivos limites de layout.
- O upload valida o arquivo, envia ao endpoint de imagem, recompõe a URL com a base da API e verifica o carregamento da imagem antes de inseri-la. Nós `imageUpload` representam uploads temporários. O formulário bloqueia o salvamento com upload pendente e a leitura remove placeholders legados.
- `ProcedureForm` usa `useBlocker` e `beforeunload` para proteger edições não salvas. Visualização e formulário usam endpoints diferentes para que uma revisão de publicado apareça na edição mantendo a versão publicada na tela de leitura dos usuários autorizados.

## Exportação para PDF

Na página de leitura, **Exportar PDF** ocupa a mesma área das demais ações e também aparece para o perfil de leitura. O botão apresenta o estado de carregamento e fica indisponível enquanto existe um download em andamento. A troca de página cancela a requisição pendente.

O serviço usa o cliente Axios autenticado, recebe um Blob e inicia o download com o nome do cabeçalho `Content-Disposition`, incluindo nomes UTF-8. Falhas na exportação ou no download acionam o toast de erro do layout protegido.

## Estilos e build

Páginas e componentes usam CSS Modules, com base e variáveis em `src/styles/`. O editor também usa SCSS modularizado por componente, extensão e nó. `vite.config.ts` carrega o plugin React e resolve `@` para `src/`.

`npm run build` executa `tsc -b && vite build` e produz `dist/`. `npm run lint` executa ESLint, e `npm run preview` serve o build localmente. Use [Desenvolvimento](development.md) para ambiente e comandos e [Publicação](deployment.md) para a integração de produção.
