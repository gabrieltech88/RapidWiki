using MediatR;
using RapidWiki.Application.Common.Authorization;
using RapidWiki.Application.Common.Dto;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.GetDepartamentosFavoritos;

public class GetDepartamentosFavoritosHandler(
    IDepartamentoRepository departamentos,
    ICurrentUser currentUser
) : IRequestHandler<GetDepartamentosFavoritosRequest, IReadOnlyList<DepartamentoDto>>
{
    public Task<IReadOnlyList<DepartamentoDto>> Handle(
        GetDepartamentosFavoritosRequest request,
        CancellationToken cancellationToken)
    {
        return departamentos.GetFavoritosAsync(
            currentUser.Id, currentUser.IsInRole(Roles.Admin), cancellationToken);
    }
}
