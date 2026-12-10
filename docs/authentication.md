# Autenticação e autorização

## Identidade e sessão

O ASP.NET Core Identity usa `IdentityUser<Guid>` e `IdentityRole<Guid>`, persistidos no MySQL. O perfil `Usuario` do domínio compartilha o GUID da conta de Identity e guarda nome, departamentos e `DeveAlterarSenha`. O login usa e-mail e senha. `AuthenticationService` trata `EmailConfirmed` como indicador de conta ativa. A administração de usuários atualiza esse campo para ativar ou desativar o login.

O `SignInManager` emite o cookie `RapidWiki.Auth`. A configuração usa `HttpOnly`, `SameSite=Lax`, `SecurePolicy=SameAsRequest` e validade do ticket de três horas. O login pede uma sessão não persistente. A SPA mantém o usuário no contexto React e deixa o navegador gerenciar o cookie, sem usar JWT no fluxo de login.

```mermaid
sequenceDiagram
    participant U as Navegador
    participant F as SPA React
    participant A as API
    participant I as ASP.NET Core Identity
    U->>F: Envia e-mail e senha
    F->>A: POST /app/v1/auth/sign_in
    A->>I: Verifica conta e senha
    I-->>A: Emite a sessão
    A-->>F: 200 id e role, com Set-Cookie
    F->>A: GET /app/v1/auth/me com cookie
    A-->>F: Perfil e indicador de troca de senha
    F-->>U: Abre o destino conforme a sessão
```

`AuthProvider` também consulta `me` ao iniciar a SPA. Sem sessão, o layout protegido redireciona para `/login`. Se `DeveAlterarSenha` estiver ativo, `ProtectedRoute` redireciona para `/change-password`. O backend valida a troca via Identity, limpa a marca no domínio e salva em transação. A tela recarrega a SPA, que busca novamente o perfil. A exigência de troca está na guarda da SPA. Os endpoints não usam uma política global para essa marca. O logout chama `POST /auth/sign_out` e o frontend limpa o usuário em memória.

No login e na restauração da sessão, o serviço valida os campos de `GET /auth/me` antes de repassar o perfil ao contexto. O mapeamento usa `nome` como `name` e `deveAlterarSenha` como `mustChangePassword`. Durante a restauração, a guarda exibe a tela de carregamento. Se a consulta falhar ou o corpo vier fora do contrato, o contexto fica sem usuário.

## Perfis e escopo de acesso

| Perfil | Acesso observado |
| --- | --- |
| `Admin` | Gerencia contas, roles e departamentos. Tem acesso global nas consultas de procedimentos e arquivos e pode gerenciar procedimentos, rascunhos e exclusão de arquivos. |
| `Editor` | Cria e gerencia procedimentos e rascunhos. Consultas e seleção do procedimento a editar aplicam os vínculos de departamento para quem não é Admin. |
| `User` | Consulta procedimentos publicados e arquivos acessíveis pelos departamentos associados. |

A API aplica atributos `Authorize` e restrições de role nos controllers. Handlers e repositórios complementam o controle usando o usuário atual, o status e os vínculos de departamento. O endpoint de seleção de departamentos para procedimentos retorna todos os departamentos para `Admin` e `Editor`. A lista de departamentos da navegação retorna os vínculos do usuário sem acesso global.

Na GMUD, `Admin` e `Editor` criam, editam as próprias GMUDs e criam GMUDs de correção. Não há aprovação de gestor na GMUD normal: quem valida o plano e comenta a execução de cada setor impactado é um `Admin` ou `Editor` vinculado àquele departamento, exceto o solicitante e o responsável técnico. Esses validadores também operam a execução (iniciar, registrar passos e comunicações e encerrar), assim como o responsável técnico, que pode ter qualquer perfil. Qualquer usuário autenticado consulta todas as GMUDs e registra ocorrências até 10 dias após a conclusão. As rotas de validação e execução exigem só a sessão; o domínio confere perfil, departamentos e vínculo com a GMUD, e o histórico registra o papel de quem agiu. Veja [GMUD](gmud.md#papéis).

A marca **Gerente** do cadastro de usuário (`Usuarios.Gerente`, editada por `Admin` na Administração) é independente do perfil e serve só à GMUD: apenas usuários marcados aprovam a GMUD emergencial depois da execução. Ela é lida do banco a cada requisição da GMUD, então vale sem novo login.

A tela de envio de arquivos é restrita a `Admin`, mas o endpoint de upload exige somente autenticação. Upload e leitura de imagens também exigem autenticação no controller e usam armazenamento por nome. Os filtros por departamento de listagem e download de arquivos são aplicados separadamente dos endpoints de imagem. Veja [API](api.md) para a permissão de cada rota.

## Referências no código

- [Serviço de autenticação](../RapidWiki.Backend/RapidWiki.Infrastructure/Services/AuthenticationService.cs) e [configuração do cookie](../RapidWiki.Backend/RapidWiki.Infrastructure/DependencyInjection.cs)
- [Roles da aplicação](../RapidWiki.Backend/RapidWiki.Application/Common/Authorization/Roles.cs) e [adaptador de claims](../RapidWiki.Backend/RapidWiki.Api/Authentication/CurrentUser.cs)
- [Serviço de sessão do frontend](../RapidWiki.Frontend/src/services/authService.ts), [provider](../RapidWiki.Frontend/src/contexts/AuthProvider.tsx) e [guarda de rotas](../RapidWiki.Frontend/src/components/ProtectedRoute/ProtectedRoute.tsx)
