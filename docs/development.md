# Desenvolvimento local

## Pré-requisitos

- SDK .NET 10 e acesso ao NuGet para restaurar a solução.
- Node.js 22.18+ da linha 22 ou Node.js 24 LTS e npm. Essa recomendação atende aos requisitos de Vite e ESLint no lockfile e permite executar o teste Node que importa arquivos TypeScript.
- Instância MySQL acessível para desenvolvimento, com um banco dedicado e um usuário com permissões para migrations, seed e operações da aplicação.
- Diretórios locais graváveis para imagens e arquivos. Use dados fictícios no ambiente de desenvolvimento.

## Configurar a API

A partir da raiz do monorepo, copie o [modelo](../RapidWiki.Backend/RapidWiki.Api/appsettings.Development.Example.json) para `RapidWiki.Backend/RapidWiki.Api/appsettings.Development.json` se o arquivo local ainda não existir. Preencha os valores do seu ambiente. O arquivo de desenvolvimento é ignorado pelo Git. As mesmas chaves podem ser fornecidas ao processo com `__` como separador de seções.

| Chave da API | Variável equivalente | Valor esperado |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | Conexão da instância MySQL dedicada a desenvolvimento |
| `Storage:ImagesPath` | `Storage__ImagesPath` | Diretório gravável para imagens do editor |
| `Storage:FilesPath` | `Storage__FilesPath` | Diretório gravável para arquivos de departamentos |
| `Seed:AdminName` | `Seed__AdminName` | Nome fictício do administrador local |
| `Seed:AdminEmail` | `Seed__AdminEmail` | E-mail fictício do administrador no banco local |
| `Seed:AdminPassword` | `Seed__AdminPassword` | Senha local que satisfaz a política do Identity, exigida ao criar a conta inicial |

Confirme a conexão antes de iniciar. `Program.cs` aplica migrations pendentes com `MigrateAsync()` e roda o seed de roles e do administrador antes de atender requisições.

```powershell
dotnet restore ./RapidWiki.Backend/RapidWiki.sln
dotnet run --project ./RapidWiki.Backend/RapidWiki.Api/RapidWiki.Api.csproj --launch-profile http
```

O perfil `http` define `Development`. O Kestrel configura explicitamente a porta HTTP `8018` em `Program.cs`, prevalecendo sobre a URL do perfil. Use o log de escuta para confirmar a porta. A base local esperada é `http://localhost:8018/app/v1`.

## Instalar o Chromium para a exportação

Instale o PowerShell 7 (`pwsh`) para executar o script fornecido pelo Microsoft.Playwright. Na raiz do monorepo, compile a API usando o SDK do host e instale o Chromium correspondente à versão do pacote.

```sh
dotnet build ./RapidWiki.Backend/RapidWiki.sln
pwsh ./RapidWiki.Backend/RapidWiki.Api/bin/Debug/net10.0/playwright.ps1 install chromium
```

No Linux, o comando abaixo também instala as bibliotecas do sistema em uma distribuição suportada. A instalação dos pacotes de sistema pode exigir privilégios de administrador.

```sh
pwsh ./RapidWiki.Backend/RapidWiki.Api/bin/Debug/net10.0/playwright.ps1 install --with-deps chromium
```

Execute a API e a SPA usando os passos deste guia. Entre com uma conta que possa ler um procedimento, abra a página de leitura e selecione **Exportar PDF**. Use `PLAYWRIGHT_BROWSERS_PATH` se o diretório dos navegadores precisar ser compartilhado. O instalador e o processo da API precisam usar o mesmo valor. Por padrão, o navegador é instalado no cache do usuário. No macOS, use o build Debug padrão, que inclui o driver local. Reserve `-p:PlaywrightPlatform=none` e os caminhos do systemd para a publicação Linux.

Para links relativos no PDF, a API usa a origem da requisição. Se o frontend local e a API rodarem em origens distintas e os links apontarem para páginas da SPA, defina `ProcedurePdf__PublicBaseUrl` com sua URL base pública completa.

## Configurar o frontend

Adicione a configuração abaixo a `RapidWiki.Frontend/.env.local` e reinicie o Vite após mudar o valor.

```dotenv
VITE_API_URL=http://localhost:8018/app/v1
```

Inicie o Vite em outro terminal, a partir da raiz.

```powershell
cd RapidWiki.Frontend
npm ci
npm run dev -- --port 5173 --strictPort
```

Abra `http://localhost:5173`. A política CORS do backend permite essa origem local e credenciais. Use `localhost` nos dois endereços para o fluxo de cookies.

## Comandos de verificação

| Comando | Diretório | Verificação |
| --- | --- | --- |
| `dotnet build ./RapidWiki.Backend/RapidWiki.sln` | Raiz | Compila a solução |
| `npm run lint` | `RapidWiki.Frontend/` | Executa ESLint |
| `npm run build` | `RapidWiki.Frontend/` | Verifica TypeScript e gera `dist/` |
| `node --test tests/procedure-content.test.mjs` | `RapidWiki.Frontend/` | Executa regressões existentes de conteúdo do editor |

`dist/` e `publish/` são versionados. Consulte [Publicação](deployment.md) para gerar a versão de produção com o driver do Playwright separado.

## Diagnóstico

| Sintoma | O que verificar |
| --- | --- |
| A API falha antes de escutar | Confira modo `Development`, conexão e permissões do MySQL. A detecção da versão e o passo de migrations precisam acessar o banco. Confira também os campos do seed. |
| O navegador bloqueia a chamada ou não restaura a sessão | Compare origem do Vite, endereço da API, `VITE_API_URL` e cookies da requisição a `/auth/me`. A porta `5173` precisa estar livre para o comando com `--strictPort`. |
| A requisição a `/auth/me` retorna `200 text/html` pelo Vite | Configure `VITE_API_URL=http://localhost:8018/app/v1` no `.env.local` do frontend desta worktree e reinicie o Vite. O servidor da SPA devolve seu HTML para a rota relativa quando a base da API está ausente. |
| A API falha ao resolver o serviço de upload ou ao gravar | Confira as chaves `Storage` e permissões do processo sobre os diretórios. A localização é lida na criação dos serviços. |
| Busca de API em Swagger retorna rota inexistente | Confira a [nota sobre OpenAPI](api.md#openapi). |

Veja [Banco de dados](database.md) para o modelo e o local das migrations.
