using MediatR;
using RapidWiki.Application.Common.Authorization;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.AdicionarDepartamentoFavorito;

public class AdicionarDepartamentoFavoritoHandler(
    IDepartamentoRepository departamentos,
    ICurrentUser currentUser
) : IRequestHandler<AdicionarDepartamentoFavoritoRequest, bool>
{
    public Task<bool> Handle(AdicionarDepartamentoFavoritoRequest request, CancellationToken cancellationToken)
    {
        return departamentos.AdicionarFavoritoAsync(
            currentUser.Id, request.DepartamentoId, currentUser.IsInRole(Roles.Admin), cancellationToken);
    }
}
