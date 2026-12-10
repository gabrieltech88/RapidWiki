using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.ConcluirGmud;

/// <summary>
/// Encerra a GMUD em execução com fim real, resultado e observações.
/// </summary>
public class ConcluirGmudHandler : IRequestHandler<ConcluirGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ConcluirGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(ConcluirGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);

        gmud.Concluir(_currentUser.Id, request.FimReal, request.Resultado, request.Observacoes);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
