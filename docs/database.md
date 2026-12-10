# Banco de dados

A RapidWiki usa MySQL com EF Core 9.0.19 e o provedor Pomelo 9.0.0. `AddInfrastructure` lê `ConnectionStrings:DefaultConnection` e detecta a versão do servidor com `ServerVersion.AutoDetect`. O [RapidWikiDbContext](../RapidWiki.Backend/RapidWiki.Infrastructure/Persistence/RapidWikiDbContext.cs) estende `IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>`.

## Mapas mentais

`AddOperacoesColaborativas` acrescenta recibos duráveis com chave composta de mapa, revisão e operação. A alteração do rascunho e a gravação do recibo usam a mesma transação. Cursores, reservas e prévias são efêmeros.


A migration `AddMapasMentais` acrescenta mapa, revisão e dois conjuntos de vínculos com departamentos. Veja [modelo e controle de versão](mind-maps.md#domínio-e-persistência).

## Modelo de aplicação

| Entidade | Dados e restrições |
| --- | --- |
| `Usuario` | GUID compartilhado com a conta Identity pelo código, nome e indicador `DeveAlterarSenha`. O modelo EF não declara uma FK entre `Usuarios` e `AspNetUsers`. |
| `Departamento` | GUID e nome com índice único. A associação com usuários delimita o acesso em consultas da aplicação. |
| `DepartamentoFavorito` | Preferência por conta na tabela `DepartamentosFavoritos`. Chave primária `(UsuarioId, DepartamentoId)`, data de criação em UTC e exclusão em cascata ao excluir o usuário ou o departamento. |
| `Procedimento` | Título, descrição, conteúdo, status, datas de criação/alteração e departamentos. Autor obrigatório, com exclusão do autor restrita enquanto houver referência. O último atualizador é opcional. |
| `ProcedimentoRascunho` | Conteúdo e metadados da revisão, editor obrigatório e vínculo com um procedimento. `ProcedimentoId` é único, permitindo até uma revisão por procedimento. |
| `Arquivo` | Nome, tipo, tamanho em bytes, data e departamentos. O GUID identifica o diretório usado para o conteúdo em disco. |

O modelo usa GUIDs nas entidades. O status de procedimento é enum no domínio e inteiro no banco. Os casos de uso exigem ao menos um departamento para gravar procedimentos e arquivos. A cardinalidade do schema nas tabelas associativas admite zero vínculos.

## Relacionamentos

O diagrama representa as relações persistidas no [snapshot de migrations](../RapidWiki.Backend/RapidWiki.Infrastructure/Persistence/Migrations/RapidWikiDbContextModelSnapshot.cs). As tabelas `AspNet*` são gerenciadas pelo Identity no mesmo banco.

```mermaid
erDiagram
    Usuarios ||--o{ Procedimentos : "autoria"
    Usuarios |o--o{ Procedimentos : "ultima atualizacao"
    Usuarios ||--o{ ProcedimentosRascunhos : "edicao"
    Procedimentos ||--o| ProcedimentosRascunhos : "revisao"
    Usuarios ||--o{ UsuarioDepartamentos : "vinculo"
    Departamentos ||--o{ UsuarioDepartamentos : "vinculo"
    Usuarios ||--o{ DepartamentosFavoritos : "preferencia"
    Departamentos ||--o{ DepartamentosFavoritos : "departamento favorito"
    Departamentos ||--o{ ProcedimentoDepartamentos : "vinculo"
    Procedimentos ||--o{ ProcedimentoDepartamentos : "vinculo"
    Departamentos ||--o{ ArquivosDepartamentos : "vinculo"
    Arquivos ||--o{ ArquivosDepartamentos : "vinculo"
    ProcedimentosRascunhos |o--o{ Departamentos : "departamentos da revisao"
    AspNetUsers ||--o{ AspNetUserRoles : "possui"
    AspNetRoles ||--o{ AspNetUserRoles : "atribui"
    AspNetUsers ||--o{ AspNetUserClaims : "possui"
    AspNetUsers ||--o{ AspNetUserLogins : "possui"
    AspNetUsers ||--o{ AspNetUserTokens : "possui"
    AspNetRoles ||--o{ AspNetRoleClaims : "possui"
```

As associações de usuários, procedimentos publicados ou em rascunho inicial, e arquivos a departamentos usam tabelas intermediárias com chaves compostas. Já a coleção `ProcedimentoRascunho.Departamentos` usa uma relação por convenção no snapshot. A FK de sombra `ProcedimentoRascunhoId` é opcional em `Departamentos`. Essa relação difere do vínculo muitos-para-muitos de `Procedimento`.

## Migrations e seed

Os arquivos e o snapshot ficam em [Infrastructure/Persistence/Migrations](../RapidWiki.Backend/RapidWiki.Infrastructure/Persistence/Migrations/). A API usa `Database.MigrateAsync()` antes de atender e em seguida chama `DatabaseSeeder`, que prepara roles e o administrador inicial conforme a configuração.

Para mapas mentais, aplique `20261210134108_AddMapasMentais` e depois `20261210150734_AddOperacoesColaborativas`. A primeira cria a persistência de mapas, rascunhos e vínculos departamentais. A segunda cria o registro de operações confirmadas e sustenta a idempotência. O conteúdo v1 e v2 é armazenado em JSON.

A migration `AddDepartamentosFavoritos` cria a tabela de preferências. Os dados de acesso continuam definidos pelos vínculos e perfis existentes.

Ao mudar o modelo com autorização, revise juntos entidade, mapeamento, migration gerada, snapshot e impacto em registros existentes. Confira o banco selecionado e valide em um MySQL local dedicado. A aplicação não oferece um procedimento operacional versionado para rollback de schema em produção. Consulte [Ambiente local](development.md) e [Publicação](deployment.md).
