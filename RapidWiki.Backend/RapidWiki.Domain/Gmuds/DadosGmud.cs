using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// Dados editáveis de uma GMUD. A ordem das listas de passos e comunicações é a ordem de exibição.
/// </summary>
public sealed record DadosGmud(
    string Titulo,
    TipoGmud Tipo,
    PrioridadeGmud Prioridade,
    string OQueSeraFeito,
    string Justificativa,
    string? RiscoNaoImplementacao,
    IReadOnlyList<string> ProtocolosIxc,
    IReadOnlyList<string> AmbientesAfetados,
    bool HaveraIndisponibilidade,
    int? DuracaoIndisponibilidadeMinutos,
    bool ImpactaClientes,
    int? QuantidadeClientes,
    NivelRisco Risco,
    string? Mitigacao,
    DateTime? InicioPrevisto,
    DateTime? FimPrevisto,
    DateTime? Deadline,
    DateTime? PontoNaoRetorno,
    bool PrecisaBackup,
    string? BackupResponsavel,
    DateTime? BackupEm,
    string? CriterioRollback,
    int? TempoRollbackMinutos,
    Guid? ResponsavelTecnicoId,
    IReadOnlyList<DadosSetorImpactado> Setores,
    IReadOnlyList<DadosPasso> PassosExecucao,
    IReadOnlyList<DadosPasso> PassosRollback,
    IReadOnlyList<DadosComunicacao> Comunicacoes);

public sealed record DadosSetorImpactado(
    Guid DepartamentoId,
    TipoImpacto TipoImpacto,
    string? Descricao);

public sealed record DadosPasso(
    string? Descricao,
    string? Responsavel);

public sealed record DadosComunicacao(
    string? Parte,
    string? Contato,
    CanalComunicacao? Canal,
    MomentoComunicacao? Momento);
