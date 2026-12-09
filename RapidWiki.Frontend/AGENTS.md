# AGENTS.md — RapidWiki Frontend

## Stack tecnológica

- React
- TypeScript
- Vite
- Tiptap

O código-fonte e o package.json são a fonte de verdade
sobre dependências, versões e arquitetura.

## Arquitetura e desenvolvimento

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

## Interface e experiência do usuário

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

## Editor de conteúdo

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

## Integração com backend

O backend está localizado em `RapidWiki.Backend/`.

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

## Estado e desempenho

- Evite estados redundantes.
- Evite efeitos e renderizações desnecessárias.
- Respeite as regras dos hooks do React.
- Considere condições de corrida em operações assíncronas.
- Evite requisições duplicadas.
- Utilize otimizações quando houver benefício concreto.
- Não introduza complexidade por otimização prematura.

## Verificações do frontend

- Execute o build, as verificações de TypeScript, o lint e os testes aplicáveis.
- Verifique os fluxos afetados pela implementação.

## Build de produção

- Toda alteração no código-fonte que afete a aplicação em produção deve ser acompanhada de um novo build.
- Antes do build de produção, defina `VITE_API_URL=/app/v1` no ambiente do processo.
- Preserve as demais variáveis de ambiente.
- Dentro de `RapidWiki.Frontend/`, execute o comando de build definido no `package.json` e verifique se a compilação foi concluída com sucesso.
- Inclua os artefatos atualizados do diretório `dist` no commit e nunca restaure os artefatos anteriores após gerar um novo build.
- Garanta que os artefatos correspondam exclusivamente ao código-fonte destinado à entrega.
- Alterações de documentação ou movimentações que preservem o código e os artefatos dispensam a atualização de `dist/`.
