using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.CancelarGmud;

/// <summary>
/// Cancela a GMUD com motivo obrigatório.
/// </summary>
public class CancelarGmudHandler : IRequestHandler<CancelarGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelarGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CancelarGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);

        gmud.Cancelar(_currentUser.Id, request.Motivo);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
