using RapidWiki.Application.Common.Authorization;
using RapidWiki.Application.Exceptions;
using RapidWiki.Application.Interfaces;
using RapidWiki.Domain.Gmuds;
using GmudEntity = RapidWiki.Domain.Entities.Gmud;

namespace RapidWiki.Application.Gmuds;

/// <summary>
/// Passos repetidos pelos casos de uso da GMUD.
/// </summary>
internal static class GmudSuporte
{
    private const string FusoHorarioDaEmpresa = "America/Sao_Paulo";

    public static async Task<GmudEntity> CarregarAsync(IGmudRepository repository, Guid id, CancellationToken cancellationToken) =>
        await repository.GetCompletaAsync(id, cancellationToken) ?? throw new GmudNaoEncontradaException();

    public static bool PerfilGestor(ICurrentUser currentUser) =>
        currentUser.IsInRole(Roles.Admin) || currentUser.IsInRole(Roles.Editor);

    /// <summary>
    /// Confere se os departamentos existem e se o responsável técnico e os validadores são usuários ativos.
    /// </summary>
    public static async Task ValidarReferenciasAsync(
        DadosGmud dados,
        IDepartamentoRepository departamentoRepository,
        IUsuarioRepository usuarioRepository,
        CancellationToken cancellationToken)
    {
        foreach (var departamentoId in dados.Setores.Select(s => s.DepartamentoId).Distinct())
        {
            if (await departamentoRepository.GetByIdAsync(departamentoId) is null)
            {
                throw new GmudOperacaoInvalidaException("Um dos setores selecionados não existe mais. Atualize a página.");
            }
        }

        var usuariosIds = dados.Setores
            .Select(s => s.ValidadorId)
            .Append(dados.ResponsavelTecnicoId)
            .OfType<Guid>()
            .ToHashSet();

        if (usuariosIds.Count == 0)
        {
            return;
        }

        var ativos = await usuarioRepository.GetIdsAtivosAsync(usuariosIds, cancellationToken);

        if (usuariosIds.Any(id => !ativos.Contains(id)))
        {
            throw new GmudOperacaoInvalidaException("O responsável técnico e os validadores precisam ser usuários ativos da wiki.");
        }
    }

    /// <summary>
    /// Próximo código GMUD-AAAA-NNNN, sequencial dentro do ano no fuso da empresa.
    /// A unicidade é garantida pelo índice único da coluna Codigo.
    /// </summary>
    public static async Task<string> ProximoCodigoAsync(IGmudRepository repository, CancellationToken cancellationToken)
    {
        var ano = AnoAtual();
        var ultimo = await repository.GetUltimoCodigoAsync(ano, cancellationToken);
        var sequencial = ultimo is null ? 1 : int.Parse(ultimo[(ultimo.LastIndexOf('-') + 1)..]) + 1;

        return $"GMUD-{ano}-{sequencial:D4}";
    }

    private static int AnoAtual()
    {
        try
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, FusoHorarioDaEmpresa).Year;
        }
        catch (TimeZoneNotFoundException)
        {
            return DateTime.UtcNow.Year;
        }
    }
}
