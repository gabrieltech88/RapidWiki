using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;
using RapidWiki.Domain.Gmuds;

namespace RapidWiki.Application.DeleteGmud;

/// <summary>
/// Exclui somente rascunhos que nunca foram enviados. Depois do primeiro envio, a GMUD é cancelada, não excluída.
/// </summary>
public class DeleteGmudHandler : IRequestHandler<DeleteGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteGmudHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(DeleteGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);

        if (gmud.SolicitanteId != _currentUser.Id)
        {
            throw new UnauthorizedAccessException("Somente o solicitante pode excluir a GMUD.");
        }

        if (!gmud.PodeSerExcluidaPor(_currentUser.Id))
        {
            throw new GmudOperacaoInvalidaException("Somente rascunhos que nunca foram enviados podem ser excluídos. Use Cancelar.");
        }

        _gmudRepository.Delete(gmud);
        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
