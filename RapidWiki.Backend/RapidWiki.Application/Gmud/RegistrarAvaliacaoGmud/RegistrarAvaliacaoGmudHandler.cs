using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.RegistrarAvaliacaoGmud;

/// <summary>
/// Registra o comentário do setor sobre a execução. O último comentário conclui a GMUD.
/// </summary>
public class RegistrarAvaliacaoGmudHandler : IRequestHandler<RegistrarAvaliacaoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarAvaliacaoGmudHandler(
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

    public async Task<Guid> Handle(RegistrarAvaliacaoGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        gmud.RegistrarAvaliacao(ator, request.SetorId, request.Status, request.Comentario);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
