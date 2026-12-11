using MediatR;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.GetGmudById;

/// <summary>
/// Detalhe com o resultado das regras e as ações disponíveis para o usuário da sessão.
/// </summary>
public class GetGmudByIdHandler : IRequestHandler<GetGmudByIdRequest, GmudDetalheDto>
{
    private readonly ICurrentUser _currentUser;
    private readonly IGmudRepository _gmudRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public GetGmudByIdHandler(ICurrentUser currentUser, IGmudRepository gmudRepository, IUsuarioRepository usuarioRepository)
    {
        _currentUser = currentUser;
        _gmudRepository = gmudRepository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<GmudDetalheDto> Handle(GetGmudByIdRequest request, CancellationToken cancellationToken)
    {
        var gmud = await GmudSuporte.CarregarAsync(_gmudRepository, request.Id, cancellationToken);
        var ator = await GmudSuporte.AtorAsync(_currentUser, _usuarioRepository);

        return GmudMapper.ParaDetalhe(gmud, ator);
    }
}
