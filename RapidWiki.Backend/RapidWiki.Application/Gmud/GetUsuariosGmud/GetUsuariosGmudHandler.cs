using MediatR;
using RapidWiki.Application.Common.Dto;

namespace RapidWiki.Application.GetUsuariosGmud;

/// <summary>
/// Usuários ativos para escolher o responsável técnico e os validadores.
/// </summary>
public class GetUsuariosGmudHandler : IRequestHandler<GetUsuariosGmudRequest, IReadOnlyList<UsuarioResumoDto>>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public GetUsuariosGmudHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public Task<IReadOnlyList<UsuarioResumoDto>> Handle(GetUsuariosGmudRequest request, CancellationToken cancellationToken) =>
        _usuarioRepository.GetAtivosAsync(cancellationToken);
}
