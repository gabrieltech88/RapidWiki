using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Entities;

public class GmudPasso
{
    public Guid Id { get; private set; }
    public Guid GmudId { get; private set; }

    public TipoPassoGmud Tipo { get; private set; }
    public int Ordem { get; private set; }
    public string Descricao { get; private set; } = string.Empty;
    public string Responsavel { get; private set; } = string.Empty;

    public StatusPassoGmud Status { get; private set; }
    public DateTime? ExecutadoEm { get; private set; }
    public Guid? ExecutadoPorId { get; private set; }
    public Usuario? ExecutadoPor { get; private set; }

    private GmudPasso()
    {
    }

    internal GmudPasso(TipoPassoGmud tipo, int ordem, string descricao, string responsavel)
    {
        Id = Guid.NewGuid();
        Tipo = tipo;
        Ordem = ordem;
        Descricao = descricao;
        Responsavel = responsavel;
        Status = StatusPassoGmud.Pendente;
    }

    internal void RegistrarStatus(StatusPassoGmud status, Guid usuarioId)
    {
        Status = status;
        ExecutadoEm = DateTime.UtcNow;
        ExecutadoPorId = usuarioId;
    }
}
