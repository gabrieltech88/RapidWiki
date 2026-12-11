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
    IReadOnlyList<string> ProtocolosIxc,
    IReadOnlyList<string> AmbientesAfetados,
    bool HaveraIndisponibilidade,
    int? DuracaoIndisponibilidadeMinutos,
    bool ImpactaClientes,
    int? QuantidadeClientes,
    string? ObservacaoClientes,
    NivelRisco Risco,
    string? RiscoExecucao,
    string? RiscoNaoImplementacao,
    DateTime? InicioPrevisto,
    DateTime? FimPrevisto,
    DateTime? Deadline,
    DateTime? DataAlternativa,
    bool PrecisaBackup,
    string? BackupResponsavel,
    DateTime? BackupEm,
    Guid? ResponsavelTecnicoId,
    IReadOnlyList<Guid> ExecutorIds,
    IReadOnlyList<Guid> ValidadorIds,
    string? RecursosNecessarios,
    IReadOnlyList<DadosPasso> PassosExecucao,
    IReadOnlyList<DadosComunicacao> Comunicacoes);

public sealed record DadosPasso(
    string? Descricao,
    string? Responsavel);

public sealed record DadosComunicacao(
    string? Parte,
    string? Contato,
    CanalComunicacao? Canal,
    MomentoComunicacao? Momento);
