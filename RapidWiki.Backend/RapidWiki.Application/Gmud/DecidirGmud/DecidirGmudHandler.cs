using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.DecidirGmud;

/// <summary>
/// Registra a decisão do aprovador. O perfil Editor ou Admin é exigido pela API; o domínio impede
/// que o solicitante decida a própria GMUD.
/// </summary>
public class DecidirGmudHandler : IRequestHandler<DecidirGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DecidirGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(DecidirGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);

        switch (request.Decisao)
        {
            case DecisaoGmud.Aprovar:
                gmud.Aprovar(_currentUser.Id, request.Parecer);
                break;
            case DecisaoGmud.Devolver:
                gmud.Devolver(_currentUser.Id, request.Parecer);
                break;
            case DecisaoGmud.Reprovar:
                gmud.Reprovar(_currentUser.Id, request.Parecer);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(request), "Decisão inválida.");
        }

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
