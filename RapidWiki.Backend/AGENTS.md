# AGENTS.md — RapidWiki Backend

## Stack tecnológica

- C#
- .NET / ASP.NET Core
- Entity Framework Core
- MySQL
- ASP.NET Core Identity

O código-fonte e os arquivos de configuração existentes são
a fonte de verdade sobre versões e arquitetura.

## Arquitetura e desenvolvimento

- Respeite a arquitetura existente.
- Preserve a separação de responsabilidades.
- Siga as convenções de nomenclatura do projeto.
- Reutilize serviços e abstrações existentes.
- Evite duplicação de código.
- Prefira soluções simples, legíveis e manuteníveis.
- Não introduza abstrações ou padrões desnecessários.
- Não adicione dependências sem justificativa técnica.
- Não realize refatorações fora do escopo da tarefa.

Antes de implementar uma solução, compreenda o fluxo atual
e identifique a causa raiz do problema.

## API e integração com frontend

O frontend está localizado em `RapidWiki.Frontend/`.

- Analise o contrato da API antes de modificá-lo.
- Preserve a compatibilidade com o frontend existente.
- Verifique os impactos de alterações em DTOs e endpoints.
- Mantenha a consistência dos códigos de status HTTP.
- Utilize os mecanismos existentes de tratamento de erros.
- Não altere contratos públicos desnecessariamente.
- Preserve as regras de autenticação e autorização.

Quando um problema envolver frontend e backend, investigue
ambos antes de determinar a origem do problema.

## Banco de dados

- Preserve a integridade dos dados existentes.
- Não execute operações destrutivas sem autorização.
- Não aplique migrations em produção.
- Não altere o schema sem necessidade.
- Analise os impactos de alterações nas entidades.
- Considere a compatibilidade com registros existentes.
- Evite consultas desnecessárias e problemas de desempenho.

## Segurança

- Nunca exponha credenciais, tokens ou segredos.
- Não adicione informações sensíveis ao código-fonte.
- Valide entradas recebidas pela aplicação.
- Preserve as regras de acesso aos procedimentos.
- Verifique autorização em operações sensíveis.
- Não desabilite mecanismos de segurança para corrigir bugs.
- Não exponha informações internas em respostas de erro.

## Publicação de produção

- Toda alteração no código-fonte que afete a aplicação em produção deve ser acompanhada de um novo publish.
- Execute o comando abaixo a partir da raiz do monorepo.

```powershell
dotnet publish .\RapidWiki.Backend\RapidWiki.Api\RapidWiki.Api.csproj -c Release -r linux-x64 --self-contained true -o .\RapidWiki.Backend\RapidWiki.Api\publish
```

- Publique em Release para Linux x64, no modo Self-contained, com o runtime do .NET incluído.
- Versione os arquivos gerados em `RapidWiki.Backend/RapidWiki.Api/publish/`.
- Garanta que os artefatos correspondam exclusivamente ao código-fonte destinado à entrega.
- Nunca incorpore alterações locais fora do escopo aos artefatos.
- Altere a configuração de publicação somente com autorização.
- Alterações de documentação ou movimentações que preservem o código e os artefatos dispensam novo publish.
