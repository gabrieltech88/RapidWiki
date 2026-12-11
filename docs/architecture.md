# Arquitetura

A RapidWiki combina uma SPA React, uma API ASP.NET Core e um banco MySQL. A solução .NET segue a separação em camadas da Clean Architecture. A Application organiza casos de uso em requests e handlers MediatR e define as interfaces implementadas pela Infrastructure.

## Camadas e dependências

As setas representam referências de projeto. A ligação pontilhada indica comunicação HTTP.

```mermaid
flowchart LR
    UI["Frontend React"] -. "/app/v1 · HTTP e cookie" .-> API["RapidWiki.Api"]
    API --> APP["RapidWiki.Application"]
    API --> INF["RapidWiki.Infrastructure"]
    INF --> APP
    INF --> DOM["RapidWiki.Domain"]
    APP --> DOM
    INF --> DB[("MySQL")]
    INF --> FS["Sistema de arquivos"]
```

| Projeto | Responsabilidade |
| --- | --- |
| `RapidWiki.Api` | Controllers, autenticação e autorização HTTP, composição de dependências, serialização e pipeline de exceções |
| `RapidWiki.Application` | Casos de uso, DTOs, mapeamentos e abstrações de identidade, armazenamento, repositórios e unidade de trabalho |
| `RapidWiki.Domain` | Entidades e estados do domínio, com operações de atualização de entidades |
| `RapidWiki.Infrastructure` | Repositórios EF Core, transações, MySQL, ASP.NET Core Identity, seed e armazenamento de arquivos |
| `RapidWiki.Tests` | Testes xUnit do domínio, sem banco de dados. Referencia o Domain e não faz parte do publish |

## Fluxo de uma requisição

1. A rota React renderiza a página. O serviço HTTP usa o cliente Axios compartilhado e a base configurada em `VITE_API_URL`.
2. O navegador envia o cookie de sessão. A API faz o binding da entrada e aplica as restrições de autenticação e perfil do endpoint.
3. O controller envia a operação com `ISender`. O handler usa `ICurrentUser` quando precisa do usuário e chama as abstrações da Application. Upload e leitura de imagens usam o serviço de armazenamento diretamente no `ArquivoController`.
4. A Infrastructure consulta ou grava o MySQL com EF Core. Arquivos e imagens usam streams e diretórios configurados. A API devolve JSON, um stream de arquivo ou uma resposta HTTP sem corpo, conforme a operação.
5. O serviço do frontend traduz o contrato para o tipo usado pela tela, que trata sucesso, carregamento, ausência de dados ou erro.

## Limites dos dados

O banco guarda contas do Identity, perfis de aplicação, departamentos, procedimentos, revisões, metadados de arquivos e GMUDs. O conteúdo do procedimento é uma string que pode guardar JSON do Tiptap ou Markdown legado. Imagens incorporadas são referenciadas por URL. O conteúdo binário das imagens e dos arquivos fica em disco. Consulte [Banco de dados](database.md), [Backend](backend.md) e [Frontend](frontend.md).

## Referências no código

- [Solução .NET](../RapidWiki.Backend/RapidWiki.sln) e [composição da API](../RapidWiki.Backend/RapidWiki.Api/Program.cs)
- [Registro da infraestrutura](../RapidWiki.Backend/RapidWiki.Infrastructure/DependencyInjection.cs)
- [Cliente Axios](../RapidWiki.Frontend/src/api/api.ts) e [rotas da SPA](../RapidWiki.Frontend/src/routes/router.tsx)
