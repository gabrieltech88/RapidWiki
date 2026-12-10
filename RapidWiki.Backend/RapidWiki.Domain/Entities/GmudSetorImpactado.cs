using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Entities;

/// <summary>
/// Setor impactado pela GMUD. Não há validador definido na abertura: quem registra a validação ou a avaliação
/// fica gravado como validador ou avaliador do setor.
/// </summary>
public class GmudSetorImpactado
{
    public Guid Id { get; private set; }
    public Guid GmudId { get; private set; }

    public Guid DepartamentoId { get; private set; }
    public Departamento Departamento { get; private set; } = null!;

    public TipoImpacto TipoImpacto { get; private set; }
    public string Descricao { get; private set; } = string.Empty;

    public Guid? ValidadorId { get; private set; }
    public Usuario? Validador { get; private set; }
    public StatusValidacao StatusValidacao { get; private set; }
    public string? ObservacaoValidacao { get; private set; }
    public DateTime? ValidadoEm { get; private set; }

    public Guid? AvaliadorId { get; private set; }
    public Usuario? Avaliador { get; private set; }
    public StatusAvaliacao StatusAvaliacao { get; private set; }
    public string? ComentarioAvaliacao { get; private set; }
    public DateTime? AvaliadoEm { get; private set; }

    private GmudSetorImpactado()
    {
    }

    internal GmudSetorImpactado(Guid departamentoId, TipoImpacto tipoImpacto, string descricao)
    {
        Id = Guid.NewGuid();
        DepartamentoId = departamentoId;
        TipoImpacto = tipoImpacto;
        Descricao = descricao;
        StatusValidacao = StatusValidacao.Pendente;
        StatusAvaliacao = StatusAvaliacao.Pendente;
    }

    internal void RegistrarValidacao(Guid validadorId, StatusValidacao status, string? observacao)
    {
        ValidadorId = validadorId;
        Validador = null;
        StatusValidacao = status;
        ObservacaoValidacao = observacao;
        ValidadoEm = DateTime.UtcNow;
    }

    internal void LimparValidacao()
    {
        ValidadorId = null;
        Validador = null;
        StatusValidacao = StatusValidacao.Pendente;
        ObservacaoValidacao = null;
        ValidadoEm = null;
    }

    internal void RegistrarAvaliacao(Guid avaliadorId, StatusAvaliacao status, string comentario)
    {
        AvaliadorId = avaliadorId;
        Avaliador = null;
        StatusAvaliacao = status;
        ComentarioAvaliacao = comentario;
        AvaliadoEm = DateTime.UtcNow;
    }
}
