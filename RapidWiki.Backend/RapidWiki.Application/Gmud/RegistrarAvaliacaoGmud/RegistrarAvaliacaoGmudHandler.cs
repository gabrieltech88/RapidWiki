using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.RegistrarAvaliacaoGmud;

/// <summary>
/// Registra o comentário do validador sobre a execução. O último comentário conclui a GMUD.
/// </summary>
public class RegistrarAvaliacaoGmudHandler : IRequestHandler<RegistrarAvaliacaoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public RegistrarAvaliacaoGmudHandler(
        ICurrentUser currentUser,
        IGmudRepository gmudRepository,
        IUsuarioRepository usuarioRepository)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Guid> Handle(RegistrarAvaliacaoGmudRequest request, CancellationToken cancellationToken)
    {
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        return await _gmudRepository.ConfirmarTransicaoAsync(request.Id, gmud =>
        {
            gmud.RegistrarAvaliacao(ator, request.Status, request.Comentario);
            return Task.CompletedTask;
        }, cancellationToken);
    }
}
