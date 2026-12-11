# AGENTS.md — RapidWiki Backend

Siga as [instruções da raiz](../AGENTS.md). Consulte [Backend](../docs/backend.md), [API](../docs/api.md), [Banco de dados](../docs/database.md) e [Autenticação](../docs/authentication.md) conforme o impacto.

## Onde implementar

| Projeto | Orientação |
| --- | --- |
| `RapidWiki.Api` | Mantenha rotas, binding, atributos de autorização e respostas HTTP nos controllers. A composição e o pipeline ficam em `Program.cs`. |
| `RapidWiki.Application` | Organize casos de uso por funcionalidade em pares `Request` e `Handler`, com `Result` ou DTO quando necessário. Coloque regras de orquestração aqui e reutilize as interfaces de `Abstractions/` e os tipos de `Common/`. |
| `RapidWiki.Domain` | Coloque entidades e enums em `Entities/` e `Enums/`. Preserve as transições e invariantes próprias das entidades, como atualização de procedimento e troca obrigatória de senha. |
| `RapidWiki.Infrastructure` | Implemente as interfaces de persistência e serviços de Identity e armazenamento. Registre as implementações em `DependencyInjection.cs`. |
| `RapidWiki.Tests` | Testes xUnit de domínio e testes de integração da GMUD com MySQL local. Consulte [Backend](../docs/backend.md) para configurar os testes de integração. |

Respeite as referências da solução. Api usa Application e Infrastructure. Application usa Domain. Infrastructure usa Application e Domain. Domain é independente. Tests referencia Domain para as regras e usa a API e a infraestrutura nos testes de integração. Siga os namespaces e nomes do código vizinho, com PascalCase em tipos e membros públicos e `_camelCase` em campos privados.

## Persistência, API e acesso

- Use os repositórios existentes, `RapidWikiDbContext` e `IUnitOfWork`. Avalie as relações e os registros existentes antes de alterar mapeamentos. Revise consultas, projeções, filtros e migrations junto com o caso de uso.
- Mantenha validações de transporte e upload no controller e condições do caso de uso no handler. Confira quais exception handlers `Program.cs` registra antes de alterar o mapeamento HTTP. Preserve códigos, formatos de erro e contratos dos consumidores.
- Use `ICurrentUser`, as roles e os filtros por departamento existentes. Confira os escopos de leitura, escrita e rascunhos. Preserve a distinção entre atributos do controller e regras do caso de uso.
- Confira o par banco/disco em mudanças de armazenamento e evite expor detalhes internos nas respostas.

## Comandos

Execute os comandos abaixo da raiz do monorepo.

```powershell
dotnet build ./RapidWiki.Backend/RapidWiki.sln
dotnet test ./RapidWiki.Backend/RapidWiki.sln
dotnet run --project ./RapidWiki.Backend/RapidWiki.Api/RapidWiki.Api.csproj --launch-profile http
```

Antes de iniciar, siga o [guia de ambiente local](../docs/development.md). A inicialização aplica migrations e seed no banco configurado.

Para mudanças no código-fonte do backend que afetem a produção, gere o publish Release self-contained para Linux x64 conforme o [guia de publicação](../docs/deployment.md). Use uma saída limpa, confira as bibliotecas nativas do QuestPDF e versione o publish. O ambiente local em macOS ARM64 usa as bibliotecas do pacote e a licença de avaliação em `Development`. A publicação exige a licença autorizada descrita no guia. Mudanças documentais dispensam novo publish.
