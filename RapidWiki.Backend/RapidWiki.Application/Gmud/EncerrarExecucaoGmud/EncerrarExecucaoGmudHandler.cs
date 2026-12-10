using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.EncerrarExecucaoGmud;

/// <summary>
/// Encerra a janela com fim real, resultado e observações; a GMUD segue para a validação da execução.
/// </summary>
public class EncerrarExecucaoGmudHandler : IRequestHandler<EncerrarExecucaoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EncerrarExecucaoGmudHandler(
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

    public async Task<Guid> Handle(EncerrarExecucaoGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        gmud.EncerrarExecucao(ator, request.FimReal, request.Resultado, request.Observacoes);

        await _unitOfWork.SaveChangesAsync();

        return gmud.Id;
    }
}
