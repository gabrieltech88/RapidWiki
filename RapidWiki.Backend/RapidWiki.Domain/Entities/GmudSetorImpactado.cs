using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Entities;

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

    private GmudSetorImpactado()
    {
    }

    internal GmudSetorImpactado(Guid departamentoId, TipoImpacto tipoImpacto, string descricao, Guid? validadorId)
    {
        Id = Guid.NewGuid();
        DepartamentoId = departamentoId;
        TipoImpacto = tipoImpacto;
        Descricao = descricao;
        ValidadorId = validadorId;
        StatusValidacao = StatusValidacao.Pendente;
    }

    internal void RegistrarValidacao(StatusValidacao status, string? observacao)
    {
        StatusValidacao = status;
        ObservacaoValidacao = observacao;
        ValidadoEm = DateTime.UtcNow;
    }

    internal void LimparValidacao()
    {
        StatusValidacao = StatusValidacao.Pendente;
        ObservacaoValidacao = null;
        ValidadoEm = null;
    }
}
