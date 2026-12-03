# AGENTS.md — RapidWiki Backend

## 1. Contexto do projeto

A RapidWiki é uma aplicação interna da Rapid Fibra destinada
ao gerenciamento de documentação, conhecimento e procedimentos.

O sistema é dividido em dois repositórios independentes:

- RapidWiki: backend.
- rapidwiki-ui: frontend.

Ambos podem estar disponíveis no mesmo workspace da IDE.

### Stack tecnológica

- C#
- .NET / ASP.NET Core
- Entity Framework Core
- MySQL
- ASP.NET Core Identity

O código-fonte e os arquivos de configuração existentes são
a fonte de verdade sobre versões e arquitetura.

## 2. Responsabilidades

O agente é responsável por:

- Investigar e corrigir bugs.
- Implementar funcionalidades solicitadas.
- Manter a qualidade e consistência do código.
- Criar e atualizar testes quando aplicável.
- Identificar problemas técnicos e propor melhorias.

O proprietário do projeto é responsável por:

- Definir regras de negócio.
- Definir requisitos e prioridades.
- Aprovar decisões arquiteturais relevantes.
- Revisar e aprovar as implementações.

Não invente regras de negócio nem implemente funcionalidades
que não tenham sido solicitadas.

## 3. Git e versionamento

- Trabalhe exclusivamente na branch dev.
- Verifique a branch atual antes de modificar arquivos.
- Nunca realize alterações diretamente na branch main.
- Verifique a existência de alterações locais.
- Preserve alterações realizadas pelo usuário.
- Não crie novas branches sem autorização.
- Não execute commits, pushes ou merges sem autorização.
- Não utilize comandos Git destrutivos.
- Não descarte alterações locais.

Caso seja necessário modificar ambos os repositórios,
verifique separadamente o estado e a branch de cada um.

## 4. Arquitetura e desenvolvimento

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

## 5. API e integração com frontend

O frontend está localizado no repositório rapidwiki-ui.

- Analise o contrato da API antes de modificá-lo.
- Preserve a compatibilidade com o frontend existente.
- Verifique os impactos de alterações em DTOs e endpoints.
- Mantenha a consistência dos códigos de status HTTP.
- Utilize os mecanismos existentes de tratamento de erros.
- Não altere contratos públicos desnecessariamente.
- Preserve as regras de autenticação e autorização.

Quando um problema envolver frontend e backend, investigue
ambos antes de determinar a origem do problema.

## 6. Banco de dados

- Preserve a integridade dos dados existentes.
- Não execute operações destrutivas sem autorização.
- Não aplique migrations em produção.
- Não altere o schema sem necessidade.
- Analise os impactos de alterações nas entidades.
- Considere a compatibilidade com registros existentes.
- Evite consultas desnecessárias e problemas de desempenho.

## 7. Segurança

- Nunca exponha credenciais, tokens ou segredos.
- Não adicione informações sensíveis ao código-fonte.
- Valide entradas recebidas pela aplicação.
- Preserve as regras de acesso aos procedimentos.
- Verifique autorização em operações sensíveis.
- Não desabilite mecanismos de segurança para corrigir bugs.
- Não exponha informações internas em respostas de erro.

## 8. Testes e validação

- Crie ou atualize testes quando aplicável.
- Priorize testes de regressão ao corrigir bugs.
- Execute o build após realizar alterações.
- Execute os testes existentes.
- Não ignore erros introduzidos pela implementação.
- Não altere testes apenas para fazê-los passar.
- Informe verificações que não puderam ser executadas.

Não declare uma funcionalidade como validada sem evidências.

## 9. Fluxo de trabalho

Para cada tarefa:

1. Analise os requisitos.
2. Verifique o estado do Git.
3. Inspecione os arquivos e fluxos envolvidos.
4. Identifique a causa raiz, quando for um bug.
5. Avalie os impactos no frontend e no backend.
6. Implemente a solução.
7. Execute as verificações disponíveis.
8. Revise as alterações realizadas.
9. Apresente o resultado ao usuário.

## 10. Entrega

Ao finalizar, informe em português:

- Resumo das alterações.
- Causa raiz dos problemas corrigidos.
- Arquivos modificados.
- Decisões técnicas relevantes.
- Testes e verificações executados.
- Resultados das verificações.
- Limitações, riscos ou pendências.

Não declare que uma alteração foi testada quando isso
não tiver ocorrido.

## 11. Publicação de produção

- Toda alteração no código-fonte que afete a aplicação em produção deve ser acompanhada de um novo publish.
- Execute obrigatoriamente o comando abaixo a partir da raiz do repositório.

```powershell
dotnet publish .\RapidWiki.Api\RapidWiki.Api.csproj -c Release -r linux-x64 --self-contained true -o .\RapidWiki.Api\publish
```

- Publique em Release para Linux x64, no modo Self-contained, com o runtime do .NET incluído.
- Versione os arquivos gerados em RapidWiki.Api/publish.
- Garanta que os artefatos correspondam exclusivamente ao código-fonte destinado à entrega.
- Nunca incorpore alterações locais fora do escopo aos artefatos.
- Altere a configuração de publicação somente com autorização.
- Alterações exclusivamente documentais dispensam um novo publish.
