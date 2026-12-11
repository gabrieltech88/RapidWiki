using MediatR;
using RapidWiki.Application.Gmuds;

namespace RapidWiki.Application.GetUsuariosGmud;

/// <summary>
/// Usuários ativos para escolher o responsável técnico, os executores e os validadores (só Editor ou Admin).
/// </summary>
public class GetUsuariosGmudHandler : IRequestHandler<GetUsuariosGmudRequest, IReadOnlyList<UsuarioGmudDto>>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public GetUsuariosGmudHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public Task<IReadOnlyList<UsuarioGmudDto>> Handle(GetUsuariosGmudRequest request, CancellationToken cancellationToken) =>
        _usuarioRepository.GetAtivosGmudAsync(cancellationToken);
}
