namespace RapidWiki.Domain.Entities;

public class DepartamentoFavorito
{
    public Guid UsuarioId { get; private set; }
    public Guid DepartamentoId { get; private set; }
    public DateTime CriadoEm { get; private set; }

    public DepartamentoFavorito(Guid usuarioId, Guid departamentoId)
    {
        UsuarioId = usuarioId;
        DepartamentoId = departamentoId;
        CriadoEm = DateTime.UtcNow;
    }
}
