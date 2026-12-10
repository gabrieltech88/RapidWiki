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
    private readonly IUnitOfWork _unitOfWork;

    public AprovarEmergencialGmudHandler(
        ICurrentUser currentUser,
        IGmudRepository gmudRepository,
        IUsuarioRepository usuarioRepository,
        IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(AprovarEmergencialGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        gmud.AprovarEmergencial(ator, request.Parecer);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
