using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.EnviarGmud;

/// <summary>
/// Envia a GMUD normal para aprovação. O código é gerado no primeiro envio.
/// </summary>
public class EnviarGmudHandler : IRequestHandler<EnviarGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;

    public EnviarGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
    }

    public Task<Guid> Handle(EnviarGmudRequest request, CancellationToken cancellationToken)
    {
        return _gmudRepository.ConfirmarTransicaoAsync(request.Id, async gmud =>
        {
            var codigo = gmud.Codigo ?? await GmudSuporte.ProximoCodigoAsync(_gmudRepository, cancellationToken);
            gmud.Enviar(_currentUser.Id, codigo);
        }, cancellationToken);
    }
}
