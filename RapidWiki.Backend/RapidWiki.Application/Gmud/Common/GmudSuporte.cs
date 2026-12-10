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
    /// Monta o ator da GMUD com o perfil da sessão e, do cadastro, a marca de gerente e os departamentos.
    /// </summary>
    public static async Task<AtorGmud> AtorAsync(ICurrentUser currentUser, IUsuarioRepository usuarioRepository)
    {
        var usuario = await usuarioRepository.GetByIdAsync(currentUser.Id)
            ?? throw new UnauthorizedAccessException("Usuário não encontrado.");

        return new AtorGmud(
            usuario.Id,
            PerfilGestor(currentUser),
            usuario.Gerente,
            usuario.Departamentos.Select(d => d.Id).ToHashSet());
    }

    /// <summary>
    /// Confere se os departamentos existem e se o responsável técnico é usuário ativo.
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

        if (dados.ResponsavelTecnicoId is not { } responsavelId)
        {
            return;
        }

        var ativos = await usuarioRepository.GetIdsAtivosAsync([responsavelId], cancellationToken);

        if (!ativos.Contains(responsavelId))
        {
            throw new GmudOperacaoInvalidaException("O responsável técnico precisa ser um usuário ativo da wiki.");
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
