using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.RegistrarValidacaoGmud;

/// <summary>
/// Registra De acordo ou Não de acordo do validador. Quem pode validar é conferido pelo domínio.
/// </summary>
public class RegistrarValidacaoGmudHandler : IRequestHandler<RegistrarValidacaoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public RegistrarValidacaoGmudHandler(
        ICurrentUser currentUser,
        IGmudRepository gmudRepository,
        IUsuarioRepository usuarioRepository)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Guid> Handle(RegistrarValidacaoGmudRequest request, CancellationToken cancellationToken)
    {
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        return await _gmudRepository.ConfirmarTransicaoAsync(request.Id, gmud =>
        {
            gmud.RegistrarValidacao(ator, request.Status, request.Observacao);
            return Task.CompletedTask;
        }, cancellationToken);
    }
}
