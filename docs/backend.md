# Backend

## Solução e dependências

A [solução .NET](../RapidWiki.Backend/RapidWiki.sln) tem quatro projetos com target `net10.0`. A API usa ASP.NET Core e `Microsoft.AspNetCore.OpenApi` 10.0.11. A Application usa MediatR 14.2.0 e AutoMapper 16.3.0. A Infrastructure usa EF Core e a integração do Identity com EF na versão 9.0.19, além do Pomelo 9.0.0 e do MySqlConnector 2.6.2 para MySQL. A geração de PDF usa Microsoft.Playwright 1.65.2 e Markdig 1.6.0. A direção das referências está em [Arquitetura](architecture.md).

## Composição e responsabilidades

- [Api](../RapidWiki.Backend/RapidWiki.Api/) concentra controllers com prefixo `/app/v1`. `Program.cs` configura MediatR, AutoMapper, JSON, CORS, Identity por meio de `AddInfrastructure` e o pipeline HTTP. `CurrentUser` adapta as claims do ASP.NET Core para `ICurrentUser`.
- [Application](../RapidWiki.Backend/RapidWiki.Application/) agrupa casos de uso por área, como `Auth/`, `Usuario/`, `Departamento/`, `Procedimento/` e `Arquivo/`. Um `Request` descreve a operação e um `Handler` valida e coordena o caso de uso. DTOs e mapeamentos comuns ficam em `Common/`. As interfaces de repositórios, identidade e armazenamento ficam sob `Abstractions/`.
- [Domain](../RapidWiki.Backend/RapidWiki.Domain/) contém as entidades e estados. Métodos como `Procedimento.Atualizar`, `ProcedimentoRascunho.Atualizar` e `Usuario.ConfirmarTrocaDeSenha` centralizam a atualização dos respectivos objetos.
- [Infrastructure](../RapidWiki.Backend/RapidWiki.Infrastructure/) implementa as abstrações. `DependencyInjection.cs` registra serviços e repositórios com escopo de requisição e compartilha o navegador de PDF por processo. `RapidWikiDbContext` concentra mapeamentos e repositórios executam filtros, projeções e paginação. `UnitOfWork` salva alterações e oferece transações, usadas na criação e atualização de usuários e na troca de senha.

## Validação e erros

O binding usa controllers com `[ApiController]`. Os controllers também verificam dados de transporte, como arquivos vazios e limites de upload. Os handlers validam condições do caso de uso, como departamentos existentes e estados do procedimento. Identity valida operações de conta, inclusive mudança de senha. Para erros HTTP, consulte [API](api.md#erros-e-respostas-http). Ao verificar um contrato, confira a etapa que pode falhar e os handlers efetivamente registrados em `Program.cs`.

## Departamentos favoritos

Os handlers de favoritos usam `ICurrentUser` e o repositório de departamentos. A listagem e a inclusão reutilizam o filtro de acesso da listagem geral. Administradores têm acesso global e os demais perfis dependem dos vínculos em `UsuarioDepartamentos`. A remoção filtra pelo par usuário e departamento, inclusive após revogação de acesso.

A inclusão usa a unidade de trabalho e trata a violação da chave composta como sucesso, inclusive em requisições simultâneas. A remoção usa uma operação direta do EF Core pelo par de chaves. Consulte os [contratos HTTP](api.md#departamentos) e o [modelo de dados](database.md#modelo-de-aplicação).

## Procedimentos e rascunhos

| Operação | Comportamento |
| --- | --- |
| Criar procedimento | Associa o usuário autenticado como autor e exige pelo menos um departamento existente. O request indica `Rascunho` ou `Publicado`. |
| Salvar rascunho de procedimento nunca publicado | Atualiza o próprio `Procedimento`, mantendo o status `Rascunho`. |
| Salvar revisão de publicado | Cria ou atualiza o `ProcedimentoRascunho` associado. A leitura continua mostrando a versão publicada e a edição passa a carregar a revisão. |
| Publicar | Atualiza o `Procedimento` com `Publicado` e remove a revisão associada, se existir. |
| Excluir rascunho | Descarta a revisão acessível ou remove o procedimento se ele ainda estiver em `Rascunho`. O identificador enviado é o do procedimento. |
| Excluir procedimento | Remove o procedimento e a revisão associada, quando presente. |

A lista de rascunhos combina procedimentos nunca publicados e revisões pendentes. As restrições de perfil e departamento estão em [Autenticação](authentication.md#perfis-e-escopo-de-acesso).

## Exportação de procedimentos para PDF

`ExportarProcedimentoPdfHandler` reaproveita `GetProcedimentoByIdRequest` para aplicar o escopo de departamento, a autorização de rascunhos iniciais e a seleção do conteúdo da página de leitura. A revisão de um procedimento publicado continua exclusiva do fluxo de edição.

A Application depende de `IProcedurePdfService`. A Infrastructure converte JSON Tiptap em HTML com elementos e atributos permitidos e usa Markdig para Markdown legado, incluindo tabelas e tarefas no estilo GitHub. O Chromium do Microsoft.Playwright gera o PDF A4 com texto selecionável, cabeçalho, rodapé e a logo oficial incluída no assembly. O PDF é gerado em memória.

A primeira exportação inicia o navegador. Cada exportação usa um contexto novo, com JavaScript, downloads e service workers desativados. O navegador opera offline e a interceptação atende somente as imagens internas resolvidas no armazenamento. Os links `http`, `https` e `mailto` permanecem clicáveis no PDF. O Markdown é processado com HTML bruto desativado.

A instância do navegador é compartilhada pela API e reiniciada na próxima solicitação se a conexão se perder. Cada processo atende até duas exportações simultâneas, com prazo de 30 segundos por exportação e fechamento do contexto em caso de cancelamento. Capacidade ocupada, falha de inicialização ou renderização e tempo excedido devolvem `503` para a exportação. Os logs de renderização registram a categoria da falha.

Imagens aparecem quando a referência corresponde a um nome válido do armazenamento, inclusive em URLs com host de ambientes anteriores. A exportação aceita JPEG, PNG, WebP e GIF com limites de 5 MiB por imagem e 25 MiB de bytes únicos por documento. Referências externas, imagens ausentes ou fora dos limites recebem uma indicação no conteúdo. A paginação pode reacomodar dimensões para respeitar as margens. Tabelas Tiptap repetem as linhas iniciais de cabeçalho quando elas formam um grupo independente.

## Imagens e arquivos

| Item | Armazenamento e acesso |
| --- | --- |
| Imagem do editor | `ImageStorageService` grava em `Storage:ImagesPath` com nome gerado e extensão definida pelo MIME. O controller aceita JPEG, PNG, WebP e GIF até 5 MiB. A leitura por nome é autenticada. A API retorna uma URL construída com o esquema e host da requisição. |
| Arquivo de departamento | `ArquivoStorageService` guarda os bytes em `Storage:FilesPath/<id>/<nome>`. O MySQL guarda nome, tipo derivado da extensão, tamanho, data e departamentos. O upload aceita extensões permitidas e até 50 MiB por arquivo, com limite de requisição de 60 MiB. |

O caso de uso de upload de arquivo grava em disco e depois salva os metadados. Em caso de falha tenta limpar o arquivo gerado. A exclusão de arquivo remove os bytes antes de excluir o registro. A listagem e o download aplicam o escopo de departamento para perfis sem acesso global. Consulte a [referência de endpoints de arquivos](api.md#imagens-e-arquivos).

Para executar a API localmente, use [Desenvolvimento](development.md). Para gerar artefatos, use [Publicação](deployment.md).
