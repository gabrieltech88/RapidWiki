using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.IniciarExecucaoGmud;

/// <summary>
/// Inicia a janela. A emergencial recebe o código neste momento.
/// </summary>
public class IniciarExecucaoGmudHandler : IRequestHandler<IniciarExecucaoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public IniciarExecucaoGmudHandler(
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

    public async Task<Guid> Handle(IniciarExecucaoGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        var codigo = gmud.Codigo ?? await GmudSuporte.ProximoCodigoAsync(_gmudRepository, cancellationToken);

        gmud.IniciarExecucao(ator, codigo);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
