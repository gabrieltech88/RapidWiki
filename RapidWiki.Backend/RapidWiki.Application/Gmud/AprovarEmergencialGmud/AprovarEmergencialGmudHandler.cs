using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.AprovarEmergencialGmud;

/// <summary>
/// Aprovação posterior da GMUD emergencial por um usuário marcado como gerente.
/// </summary>
public class AprovarEmergencialGmudHandler : IRequestHandler<AprovarEmergencialGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public AprovarEmergencialGmudHandler(
        ICurrentUser currentUser,
        IGmudRepository gmudRepository,
        IUsuarioRepository usuarioRepository)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Guid> Handle(AprovarEmergencialGmudRequest request, CancellationToken cancellationToken)
    {
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        return await _gmudRepository.ConfirmarTransicaoAsync(request.Id, gmud =>
        {
            gmud.AprovarEmergencial(ator, request.Parecer);
            return Task.CompletedTask;
        }, cancellationToken);
    }
}
