# Publicação

A operação conhecida usa Linux e o serviço systemd `rapidwiki.service`. Este guia registra a geração de artefatos no monorepo e os requisitos que decorrem do código. Use a infraestrutura de produção somente em atividade autorizada.

## Backend

Para uma mudança de código que afete produção, gere o publish Release, self-contained, para `linux-x64`. O runtime .NET acompanha o artefato. Execute da raiz do monorepo.

```powershell
dotnet publish ./RapidWiki.Backend/RapidWiki.Api/RapidWiki.Api.csproj -c Release -r linux-x64 --self-contained true -o ./RapidWiki.Backend/RapidWiki.Api/publish
```

`RapidWiki.Backend/RapidWiki.Api/publish/` é ignorado pelo Git. Confira se o conteúdo veio exclusivamente da versão da entrega e se nenhum arquivo de configuração local ou segredo foi incorporado. Mudanças exclusivamente documentais dispensam novo publish.

### Chromium em Linux x64

O publish inclui o driver do Microsoft.Playwright para o runtime de destino. Instale separadamente o Chromium da versão usada no build e as dependências nativas, incluindo as bibliotecas do Chromium e as fontes de sistema. Em uma distribuição Linux x64 suportada pelo Playwright, instale PowerShell 7 para rodar os comandos abaixo no host de destino.

```sh
pwsh ./playwright.ps1 install-deps chromium
pwsh ./playwright.ps1 install chromium
```

Execute o primeiro comando com os privilégios necessários para instalar pacotes do sistema. Execute o segundo com a conta da API ou com `PLAYWRIGHT_BROWSERS_PATH` apontando para um diretório persistente e acessível pela conta do serviço. Nesse caso, configure o mesmo caminho no serviço antes de iniciar. Use uma conta sem privilégios e um ambiente com namespaces de usuário e sandbox do Chromium disponíveis. Confira a permissão de execução dos binários após transferir os artefatos e preserve a pasta oculta `.playwright`. Repita a instalação do navegador quando mudar a versão do pacote.

O executável Node empacotado no driver Playwright 1.65.2 para Linux x64 tem cerca de 146 MiB. Revise e transfira o publish completo como artefato fora do Git.

Se a origem recebida pela API não representar a URL pública da SPA atrás do proxy, configure `ProcedurePdf__PublicBaseUrl` como a URL base pública para resolver os links relativos. Essa configuração afeta somente links clicáveis. As imagens do PDF usam o armazenamento da aplicação e são renderizadas offline.

## Frontend

O build de produção usa `VITE_API_URL=/app/v1`. O valor é incorporado pelo Vite no build. Execute no frontend mantendo as demais variáveis do processo.

```powershell
cd RapidWiki.Frontend
npm ci
$env:VITE_API_URL = '/app/v1'
npm run build
```

`RapidWiki.Frontend/dist/` é ignorado pelo Git. Revise o build gerado para a versão da entrega. Mudanças exclusivamente documentais dispensam novo build.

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
