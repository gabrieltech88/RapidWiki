using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.RegistrarComunicacaoGmud;

/// <summary>
/// Marca uma comunicação prevista como enviada ou não enviada.
/// </summary>
public class RegistrarComunicacaoGmudHandler : IRequestHandler<RegistrarComunicacaoGmudRequest, Guid>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public RegistrarComunicacaoGmudHandler(
        ICurrentUser currentUser,
        IGmudRepository gmudRepository,
        IUsuarioRepository usuarioRepository)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Guid> Handle(RegistrarComunicacaoGmudRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        gmud.RegistrarEnvioComunicacao(ator, request.ComunicacaoId, request.Enviada);

        await _gmudRepository.SalvarAsync(cancellationToken);

        return gmud.Id;
    }
}
