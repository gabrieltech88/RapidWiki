using RapidWiki.Application.Common.Dto;
using RapidWiki.Domain.Entities;

namespace RapidWiki.Application.Interfaces;

public interface IDepartamentoRepository : IRepository<Departamento>
{
    Task<IEnumerable<Departamento>> GetByUserAsync(Guid usuarioId, bool hasGlobalAccess, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DepartamentoDto>> GetFavoritosAsync(
        Guid usuarioId, bool hasGlobalAccess, CancellationToken cancellationToken);

    Task<bool> AdicionarFavoritoAsync(
        Guid usuarioId, Guid departamentoId, bool hasGlobalAccess, CancellationToken cancellationToken);

    Task RemoverFavoritoAsync(Guid usuarioId, Guid departamentoId, CancellationToken cancellationToken);
}