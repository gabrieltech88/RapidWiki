using RapidWiki.Application.GetGmuds;
using RapidWiki.Domain.Entities;

namespace RapidWiki.Application.Interfaces;

public interface IGmudRepository
{
    Task AddAsync(Gmud gmud, CancellationToken cancellationToken = default);

    /// <summary>
    /// GMUD rastreada com listas, usuários e departamentos, pronta para transições e para o detalhe.
    /// </summary>
    Task<Gmud?> GetCompletaAsync(Guid id, CancellationToken cancellationToken = default);

    Task<GetGmudsResult> GetPagedAsync(GetGmudsRequest filtro, CancellationToken cancellationToken = default);

    Task<string?> GetUltimoCodigoAsync(int ano, CancellationToken cancellationToken = default);

    Task<bool> ExisteComDepartamentoAsync(Guid departamentoId, CancellationToken cancellationToken = default);

    void Delete(Gmud gmud);
}
