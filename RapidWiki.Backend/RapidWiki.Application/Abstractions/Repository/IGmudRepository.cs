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

    Task SalvarAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Serializa as decisões coletivas e as transições que atribuem código. A transição
    /// recebe o agregado carregado após o bloqueio e é confirmada na mesma transação.
    /// </summary>
    Task<Guid> ConfirmarTransicaoAsync(
        Guid id, Func<Gmud, Task> transicao, CancellationToken cancellationToken);

    Task<long> ReservarNumeroAsync(int ano, CancellationToken cancellationToken);

    Task<bool> ExisteComDepartamentoAsync(Guid departamentoId, CancellationToken cancellationToken = default);

    void Delete(Gmud gmud);
}
