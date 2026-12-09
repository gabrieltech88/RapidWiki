# Publicação

A operação conhecida usa Linux e o serviço systemd `rapidwiki.service`. Este guia registra a geração de artefatos no monorepo e os requisitos que decorrem do código. Use a infraestrutura de produção somente em atividade autorizada.

## Backend

Para uma mudança de código que afete produção, gere o publish Release, self-contained, para `linux-x64`. O runtime .NET acompanha o artefato. Execute da raiz do monorepo.

```powershell
dotnet publish ./RapidWiki.Backend/RapidWiki.Api/RapidWiki.Api.csproj -c Release -r linux-x64 --self-contained true -o ./RapidWiki.Backend/RapidWiki.Api/publish
```

`RapidWiki.Backend/RapidWiki.Api/publish/` é versionado. Confira se o conteúdo veio exclusivamente da versão da entrega e se nenhum arquivo de configuração local ou segredo foi incorporado. Mudanças exclusivamente documentais dispensam novo publish.

## Frontend

O build de produção usa `VITE_API_URL=/app/v1`. O valor é incorporado pelo Vite no build. Execute no frontend mantendo as demais variáveis do processo.

```powershell
cd RapidWiki.Frontend
npm ci
$env:VITE_API_URL = '/app/v1'
npm run build
```

`RapidWiki.Frontend/dist/` é versionado. Revise os artefatos gerados junto com o código da entrega. Mudanças exclusivamente documentais dispensam novo build.

## Configuração de execução

| Área | Requisito verificável |
| --- | --- |
| API e SPA | A SPA chama `/app/v1` na própria origem em produção. A camada de hospedagem precisa servir os artefatos da SPA, encaminhar a API preservando o prefixo e permitir que uma atualização de rota da SPA carregue o `index.html`. |
| Sessão | O navegador usa o cookie da API. A configuração de TLS e do encaminhamento de requisições precisa ser conferida em conjunto com a [configuração do cookie](authentication.md). |
| MySQL | Forneça `ConnectionStrings__DefaultConnection` pela configuração do ambiente. Na inicialização, a API aplica migrations e executa seed sobre o banco selecionado. |
| Seed | Configure `Seed__AdminName` e `Seed__AdminEmail`. `Seed__AdminPassword` é necessária se a conta inicial precisar ser criada. |
| Armazenamento | Dê ao processo acesso de leitura e escrita em `Storage__ImagesPath` e `Storage__FilesPath`. Os diretórios precisam persistir entre entregas. A restauração deve considerar juntos o banco e os bytes em disco. |

Consulte [Desenvolvimento](development.md#configurar-a-api) para o significado das chaves e [Backend](backend.md#imagens-e-arquivos) para a relação entre arquivos e metadados.

## Atualização e rollback

O repositório documenta a geração e o versionamento dos artefatos. A instalação no servidor, os passos associados ao `rapidwiki.service` e o rollback dependem de confirmação com o responsável pela operação. Antes de uma atualização autorizada, confirme a versão, os artefatos dos dois projetos e o impacto de migrations no MySQL. Um retorno dos binários à versão anterior não reverte automaticamente as migrations aplicadas no início da execução.

Pendências de confirmação operacional

- Unidade systemd e forma de instalação dos artefatos.
- Configuração efetiva de TLS, proxy, fallback da SPA e verificação de saúde.
- Mecanismo de injeção de configuração sensível e permissões do serviço.
- Procedimento de backup e restauração de MySQL, imagens e arquivos, incluindo como preservar a consistência entre eles.
- Sequência autorizada de atualização, validação pós-publicação e rollback, incluindo compatibilidade de schema.
