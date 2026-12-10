using RapidWiki.Domain.Enums;
using RapidWiki.Domain.Gmuds;

namespace RapidWiki.Application.Gmuds;

/// <summary>
/// Corpo enviado pelo formulário ao criar ou editar uma GMUD. As datas devem vir em ISO 8601 com fuso.
/// </summary>
public record GmudFormulario
{
    public string Titulo { get; init; } = string.Empty;
    public TipoGmud Tipo { get; init; }
    public PrioridadeGmud Prioridade { get; init; }
    public string? OQueSeraFeito { get; init; }
    public string? Justificativa { get; init; }
    public string? RiscoNaoImplementacao { get; init; }
    public List<string> ProtocolosIxc { get; init; } = [];
    public List<string> AmbientesAfetados { get; init; } = [];
    public bool HaveraIndisponibilidade { get; init; }
    public int? DuracaoIndisponibilidadeMinutos { get; init; }
    public bool ImpactaClientes { get; init; }
    public int? QuantidadeClientes { get; init; }
    public NivelRisco Risco { get; init; }
    public string? Mitigacao { get; init; }
    public DateTime? InicioPrevisto { get; init; }
    public DateTime? FimPrevisto { get; init; }
    public DateTime? Deadline { get; init; }
    public DateTime? PontoNaoRetorno { get; init; }
    public bool PrecisaBackup { get; init; }
    public string? BackupResponsavel { get; init; }
    public DateTime? BackupEm { get; init; }
    public string? CriterioRollback { get; init; }
    public int? TempoRollbackMinutos { get; init; }
    public Guid? ResponsavelTecnicoId { get; init; }
    public List<DadosSetorImpactado> Setores { get; init; } = [];
    public List<DadosPasso> PassosExecucao { get; init; } = [];
    public List<DadosPasso> PassosRollback { get; init; } = [];
    public List<DadosComunicacao> Comunicacoes { get; init; } = [];

    public DadosGmud ParaDados() => new(
        Titulo,
        Tipo,
        Prioridade,
        OQueSeraFeito ?? string.Empty,
        Justificativa ?? string.Empty,
        RiscoNaoImplementacao,
        ProtocolosIxc ?? [],
        AmbientesAfetados ?? [],
        HaveraIndisponibilidade,
        DuracaoIndisponibilidadeMinutos,
        ImpactaClientes,
        QuantidadeClientes,
        Risco,
        Mitigacao,
        InicioPrevisto,
        FimPrevisto,
        Deadline,
        PontoNaoRetorno,
        PrecisaBackup,
        BackupResponsavel,
        BackupEm,
        CriterioRollback,
        TempoRollbackMinutos,
        ResponsavelTecnicoId,
        Setores ?? [],
        PassosExecucao ?? [],
        PassosRollback ?? [],
        Comunicacoes ?? []);
}
