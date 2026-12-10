using RapidWiki.Application.Common.Dto;
using RapidWiki.Application.Interfaces;
using RapidWiki.Domain.Entities;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<(IReadOnlyCollection<Usuario> Items, int TotalItems)> GetPagedAsync(int page,string? search,int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Usuários com login ativo, ordenados por nome, para seleção em formulários.
    /// </summary>
    Task<IReadOnlyList<UsuarioResumoDto>> GetAtivosAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Dos IDs informados, devolve os que pertencem a usuários com login ativo.
    /// </summary>
    Task<IReadOnlyCollection<Guid>> GetIdsAtivosAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
}
