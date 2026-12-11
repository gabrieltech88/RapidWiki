namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// Quem está agindo na GMUD, com o que vem de fora dela: o perfil e a marca de gerente do usuário.
/// A aplicação monta o ator a partir da sessão e do cadastro; a GMUD decide o que ele pode fazer.
/// </summary>
/// <param name="PerfilGestor">Perfil Editor ou Admin.</param>
/// <param name="Gerente">Marcado como gerente no cadastro: aprova GMUD emergencial.</param>
public sealed record AtorGmud(Guid Id, bool PerfilGestor, bool Gerente);
