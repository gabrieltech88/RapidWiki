using MediatR;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.RemoverDepartamentoFavorito;

public class RemoverDepartamentoFavoritoHandler(
    IDepartamentoRepository departamentos,
    ICurrentUser currentUser
) : IRequestHandler<RemoverDepartamentoFavoritoRequest>
{
    public Task Handle(RemoverDepartamentoFavoritoRequest request, CancellationToken cancellationToken)
    {
        return departamentos.RemoverFavoritoAsync(currentUser.Id, request.DepartamentoId, cancellationToken);
    }
}
