namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// Quem está agindo na GMUD, com o que vem de fora dela: o perfil, a marca de gerente e os departamentos do usuário.
/// A aplicação monta o ator a partir da sessão e do cadastro; a GMUD decide o que ele pode fazer.
/// </summary>
/// <param name="PerfilGestor">Perfil Editor ou Admin.</param>
/// <param name="Gerente">Marcado como gerente no cadastro: aprova GMUD emergencial.</param>
/// <param name="Departamentos">Departamentos aos quais o usuário está vinculado.</param>
public sealed record AtorGmud(Guid Id, bool PerfilGestor, bool Gerente, IReadOnlySet<Guid> Departamentos)
{
    /// <summary>
    /// Editor ou Admin vinculado ao departamento responde pelo setor na validação.
    /// </summary>
    public bool RespondePeloSetor(Guid departamentoId) => PerfilGestor && Departamentos.Contains(departamentoId);
}
