namespace RapidWiki.Domain.Entities;

public sealed class MapaMentalOperacao
{
    public Guid MapaMentalId { get; private set; }
    public Guid RevisaoId { get; private set; }
    public Guid Id { get; private set; }
    public Guid AutorId { get; private set; }
    public long Versao { get; private set; }
    public string Assinatura { get; private set; } = null!;
    public DateTime ConfirmadaEm { get; private set; }

    private MapaMentalOperacao() { }

    public MapaMentalOperacao(Guid mapaMentalId, Guid revisaoId, Guid id, Guid autorId, long versao,
        string assinatura, DateTime confirmadaEm)
    {
        MapaMentalId = mapaMentalId;
        RevisaoId = revisaoId;
        Id = id;
        AutorId = autorId;
        Versao = versao;
        Assinatura = assinatura;
        ConfirmadaEm = confirmadaEm;
    }
}
