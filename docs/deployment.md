# Publicação

A operação conhecida usa Linux e o serviço systemd `rapidwiki.service`. Este guia registra a geração de artefatos no monorepo e os requisitos que decorrem do código. Use a infraestrutura de produção somente em atividade autorizada.

## Backend

Gere o publish em Release, self-contained, para `linux-x64`, a partir da raiz do monorepo. Use um diretório de saída novo e vazio. Após conferir a saída, substitua a pasta `RapidWiki.Backend/RapidWiki.Api/publish/` pelo conteúdo gerado.

```sh
publish_tmp="$(mktemp -d)"
dotnet publish ./RapidWiki.Backend/RapidWiki.Api/RapidWiki.Api.csproj -c Release -r linux-x64 --self-contained true -p:PlaywrightPlatform=none -o "$publish_tmp"
```

O publish versionado inclui o runtime .NET e `Microsoft.Playwright.dll`. Confira a ausência de `.playwright`, binários de navegador e configurações locais. Verifique o limite de 100 MiB por arquivo antes de adicionar a saída ao Git. Mudanças exclusivamente documentais dispensam novo publish.

### Driver e Chromium em Linux x64

Use o driver da mesma versão do pacote NuGet Microsoft.Playwright usado na compilação. Para a versão 1.65.2, prepare fora do repositório um arquivo `playwright-driver-1.65.2-linux-x64.tar.gz` com `.playwright/package`, `.playwright/node/linux-x64` e `.playwright/node/LICENSE`, extraídos da mesma versão do pacote. Essa seleção inclui o executável do driver e os arquivos da CLI. O Node empacotado no driver excede o limite de 100 MiB por arquivo do GitHub.

Em uma distribuição Linux x64 suportada pelo Playwright, extraia o arquivo com destino a `/opt/rapidwiki/playwright/1.65.2` para obter `/opt/rapidwiki/playwright/1.65.2/.playwright`. Preserve a pasta oculta e as permissões de execução. Instale as dependências nativas e fontes com os privilégios exigidos pelo gerenciador de pacotes. Execute a instalação do Chromium como a conta do serviço, com permissão de escrita em `/opt/rapidwiki/browsers`.

```sh
/opt/rapidwiki/playwright/1.65.2/.playwright/node/linux-x64/node /opt/rapidwiki/playwright/1.65.2/.playwright/package/cli.js install-deps chromium
PLAYWRIGHT_BROWSERS_PATH=/opt/rapidwiki/browsers /opt/rapidwiki/playwright/1.65.2/.playwright/node/linux-x64/node /opt/rapidwiki/playwright/1.65.2/.playwright/package/cli.js install chromium
```

Configure as variáveis no drop-in de `rapidwiki.service` com o caminho do diretório que contém `.playwright` e o mesmo cache usado na instalação.

```ini
[Service]
Environment="PLAYWRIGHT_DRIVER_SEARCH_PATH=/opt/rapidwiki/playwright/1.65.2"
Environment="PLAYWRIGHT_BROWSERS_PATH=/opt/rapidwiki/browsers"
```

A conta do serviço precisa atravessar os diretórios e ler e executar o driver e os navegadores. Use uma conta sem privilégios e um host com namespaces de usuário e sandbox do Chromium disponíveis. Quando a versão do pacote mudar, prepare o driver da nova versão, instale a revisão correspondente do Chromium e atualize `PLAYWRIGHT_DRIVER_SEARCH_PATH` junto com o publish.

Se a origem recebida pela API não representar a URL pública da SPA atrás do proxy, configure `ProcedurePdf__PublicBaseUrl` como a URL base pública para resolver os links relativos. Essa configuração afeta somente links clicáveis. As imagens do PDF usam o armazenamento da aplicação e são renderizadas offline.

## Frontend

O build de produção usa `VITE_API_URL=/app/v1`. O valor é incorporado pelo Vite no build. Execute no frontend mantendo as demais variáveis do processo.

```powershell
cd RapidWiki.Frontend
npm ci
$env:VITE_API_URL = '/app/v1'
npm run build
```

`RapidWiki.Frontend/dist/` é versionado junto com `publish/` enquanto o CI/CD não estiver implementado. Revise o build gerado para a versão da entrega. Mudanças exclusivamente documentais dispensam novo build.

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

O repositório documenta a geração dos artefatos. A instalação no servidor, os passos associados ao `rapidwiki.service` e o rollback dependem de confirmação com o responsável pela operação. Antes de uma atualização autorizada, confirme a versão, os artefatos dos dois projetos e o impacto de migrations no MySQL. Um retorno dos binários à versão anterior não reverte automaticamente as migrations aplicadas no início da execução.

Pendências de confirmação operacional

- Unidade systemd e forma de instalação dos artefatos.
- Configuração efetiva de TLS, proxy, fallback da SPA e verificação de saúde.
- Mecanismo de injeção de configuração sensível e permissões do serviço.
- Procedimento de backup e restauração de MySQL, imagens e arquivos, incluindo como preservar a consistência entre eles.
- Sequência autorizada de atualização, validação pós-publicação e rollback, incluindo compatibilidade de schema.
