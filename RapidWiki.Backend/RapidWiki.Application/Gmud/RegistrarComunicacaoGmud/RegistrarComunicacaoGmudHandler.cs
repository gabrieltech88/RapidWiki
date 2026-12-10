using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.RegistrarComunicacaoGmud;

/// <summary>
/// Marca ou desmarca o envio de uma comunicação.
/// </summary>
public class RegistrarComunicacaoGmudHandler : IRequestHandler<RegistrarComunicacaoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarComunicacaoGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(RegistrarComunicacaoGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);

        gmud.RegistrarEnvioComunicacao(_currentUser.Id, request.ComunicacaoId, request.Enviada);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
