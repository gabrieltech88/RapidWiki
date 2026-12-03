# AGENTS.md — RapidWiki Frontend

## 1. Contexto do projeto

A RapidWiki é uma aplicação interna da Rapid Fibra destinada
ao gerenciamento de documentação, conhecimento e procedimentos.

O sistema é dividido em dois repositórios independentes:

- RapidWiki: backend.
- rapidwiki-ui: frontend.

Ambos podem estar disponíveis no mesmo workspace da IDE.

### Stack tecnológica

- React
- TypeScript
- Vite
- Tiptap

O código-fonte e o package.json são a fonte de verdade
sobre dependências, versões e arquitetura.

## 2. Responsabilidades

O agente é responsável por:

- Investigar e corrigir bugs.
- Implementar funcionalidades solicitadas.
- Melhorar a experiência do usuário.
- Preservar a consistência visual da aplicação.
- Manter a qualidade e organização do código.
- Criar e atualizar testes quando aplicável.

O proprietário do projeto é responsável por:

- Definir regras de negócio.
- Definir requisitos e prioridades.
- Aprovar mudanças arquiteturais relevantes.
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

- Respeite a estrutura existente de diretórios.
- Siga os padrões de desenvolvimento do projeto.
- Reutilize componentes, hooks e serviços existentes.
- Mantenha a separação entre interface e lógica.
- Evite duplicação de código.
- Utilize tipagem adequada em TypeScript.
- Evite any e coerções de tipo desnecessárias.
- Não suprima erros de TypeScript para contornar problemas.
- Prefira soluções simples, legíveis e manuteníveis.
- Não introduza dependências sem justificativa técnica.
- Não realize refatorações fora do escopo da tarefa.

## 5. Interface e experiência do usuário

- Preserve a identidade visual da RapidWiki.
- Utilize os componentes existentes sempre que possível.
- Respeite os padrões de cores, tipografia e espaçamento.
- Preserve a responsividade das interfaces.
- Considere acessibilidade e navegação por teclado.
- Mantenha consistência entre páginas e componentes.
- Implemente estados de carregamento, erro e ausência de dados.
- Forneça feedback adequado após operações.
- Utilize confirmações para ações destrutivas.
- Proteja alterações não salvas quando aplicável.

Não redesenhe interfaces sem solicitação explícita.

## 6. Editor de conteúdo

O editor de procedimentos utiliza Tiptap.

Ao realizar alterações relacionadas ao editor:

- Analise as extensões e componentes existentes.
- Preserve a compatibilidade com conteúdos anteriores.
- Preserve formatações, imagens, tabelas e anexos.
- Garanta consistência entre edição e visualização.
- Verifique a serialização e desserialização do conteúdo.
- Considere o carregamento assíncrono dos dados.
- Trate corretamente estados de upload e falhas.
- Evite perda de conteúdo durante operações de edição.
- Preserve as permissões relacionadas aos procedimentos.

Não substitua o editor ou seu formato de persistência
sem autorização explícita.

## 7. Integração com backend

O backend está localizado no repositório RapidWiki.

- Utilize os serviços HTTP existentes.
- Respeite os contratos da API.
- Não invente endpoints ou propriedades de respostas.
- Verifique DTOs e endpoints reais quando necessário.
- Trate erros de comunicação adequadamente.
- Preserve os mecanismos de autenticação.
- Não exponha credenciais ou informações sensíveis.
- Não utilize dados fictícios para mascarar problemas.
- Não contorne regras de autorização do backend.

Quando um problema envolver frontend e backend, investigue
ambos antes de determinar a origem do problema.

Modifique o backend somente quando necessário para atender
aos requisitos da tarefa.

## 8. Estado e desempenho

- Evite estados redundantes.
- Evite efeitos e renderizações desnecessárias.
- Respeite as regras dos hooks do React.
- Considere condições de corrida em operações assíncronas.
- Evite requisições duplicadas.
- Utilize otimizações quando houver benefício concreto.
- Não introduza complexidade por otimização prematura.

## 9. Testes e validação

- Crie ou atualize testes quando aplicável.
- Priorize testes de regressão ao corrigir bugs.
- Execute o build da aplicação.
- Execute as verificações de TypeScript.
- Execute o lint e os testes, quando disponíveis.
- Verifique os fluxos afetados pela implementação.
- Não ignore erros introduzidos pela implementação.
- Não altere testes apenas para fazê-los passar.
- Informe verificações que não puderam ser executadas.

Não declare uma funcionalidade como validada sem evidências.

## 10. Fluxo de trabalho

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

## 11. Entrega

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

## 12. Build de produção

- Toda alteração no código-fonte que afete a aplicação em produção deve ser acompanhada de um novo build.
- Antes do build, configure a variável de ambiente que define a URL da API.
- Comente a configuração que utiliza a URL local e descomente a que utiliza o caminho relativo `/app/v1`.
- Preserve as demais variáveis de ambiente.
- Execute o comando de build definido no `package.json` e verifique se a compilação foi concluída com sucesso.
- Inclua os artefatos atualizados do diretório `dist` no commit e nunca restaure os artefatos anteriores após gerar um novo build.
- Garanta que os artefatos correspondam exclusivamente ao código-fonte destinado à entrega.
- Alterações exclusivamente documentais dispensam um novo build.
