# RapidWiki

A RapidWiki é a aplicação interna da Rapid Fibra para documentação, conhecimento e procedimentos. A branch `main` é a linha de produção e `dev` é a linha de desenvolvimento.

| Caminho | Conteúdo |
| --- | --- |
| `RapidWiki.Backend/` | Solução ASP.NET Core com os projetos API, Application, Domain e Infrastructure, EF Core, MySQL e ASP.NET Core Identity |
| `RapidWiki.Frontend/` | Aplicação React e TypeScript com Vite e Tiptap, arquivos públicos e testes |

## Backend

Use o SDK .NET 10. A partir da raiz do monorepo, use o comando abaixo para compilar a solução.

```powershell
dotnet build .\RapidWiki.Backend\RapidWiki.sln
```

Para executar a API localmente, prepare as configurações locais com base em `RapidWiki.Backend/RapidWiki.Api/appsettings.Development.Example.json`. O arquivo `appsettings.Development.json` é ignorado pelo Git.

## Frontend

Dentro de `RapidWiki.Frontend`, use uma versão do Node.js compatível com o Vite instalado e execute os comandos abaixo.

```powershell
npm ci
npm run dev
```

Configure `VITE_API_URL` em `RapidWiki.Frontend/.env.local` com a URL da API do ambiente local. Em produção, mantenha `VITE_API_URL=/app/v1` e execute `npm run build` no diretório do frontend.

## Artefatos e instruções

Os artefatos versionados ficam em `RapidWiki.Backend/RapidWiki.Api/publish/` e `RapidWiki.Frontend/dist/`. As instruções de trabalho e geração dos artefatos estão no `AGENTS.md` da raiz e nos arquivos `AGENTS.md` de cada projeto.
