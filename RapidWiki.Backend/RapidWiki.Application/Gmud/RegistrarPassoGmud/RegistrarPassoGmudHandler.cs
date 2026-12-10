using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.RegistrarPassoGmud;

/// <summary>
/// Registra o status de um passo de execução ou de rollback durante a janela.
/// </summary>
public class RegistrarPassoGmudHandler : IRequestHandler<RegistrarPassoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarPassoGmudHandler(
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

    public async Task<Guid> Handle(RegistrarPassoGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        gmud.RegistrarStatusPasso(ator, request.PassoId, request.Status);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
