using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Entities;

/// <summary>
/// Problema percebido depois da conclusão da GMUD. Não tem ciclo de tratamento:
/// serve para medir a qualidade das mudanças executadas.
/// </summary>
public class GmudOcorrencia
{
    public Guid Id { get; private set; }
    public Guid GmudId { get; private set; }

    public TipoOcorrencia Tipo { get; private set; }
    public string Descricao { get; private set; } = string.Empty;

    public Guid? DepartamentoId { get; private set; }
    public Departamento? Departamento { get; private set; }

    public Guid RegistradaPorId { get; private set; }
    public Usuario RegistradaPor { get; private set; } = null!;
    public DateTime RegistradaEm { get; private set; }

    private GmudOcorrencia()
    {
    }

    internal GmudOcorrencia(Guid usuarioId, TipoOcorrencia tipo, string descricao, Guid? departamentoId)
    {
        Id = Guid.NewGuid();
        Tipo = tipo;
        Descricao = descricao;
        DepartamentoId = departamentoId;
        RegistradaPorId = usuarioId;
        RegistradaEm = DateTime.UtcNow;
    }
}
