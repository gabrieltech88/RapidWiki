using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.RegistrarValidacaoGmud;

/// <summary>
/// Registra a validação do setor pelo validador definido na GMUD.
/// </summary>
public class RegistrarValidacaoGmudHandler : IRequestHandler<RegistrarValidacaoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarValidacaoGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(RegistrarValidacaoGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);

        gmud.RegistrarValidacao(_currentUser.Id, request.SetorId, request.Status, request.Observacao);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
