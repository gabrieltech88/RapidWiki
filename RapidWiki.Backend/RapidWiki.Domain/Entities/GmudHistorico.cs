using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Entities;

public class GmudHistorico
{
    public Guid Id { get; private set; }
    public Guid GmudId { get; private set; }

    public Guid UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;

    public PapelGmud Papel { get; private set; }
    public AcaoGmud Acao { get; private set; }
    public StatusGmud? StatusAnterior { get; private set; }
    public StatusGmud StatusNovo { get; private set; }
    public string? Comentario { get; private set; }
    public DateTime Data { get; private set; }

    private GmudHistorico()
    {
    }

    internal GmudHistorico(Guid usuarioId, PapelGmud papel, AcaoGmud acao, StatusGmud? statusAnterior, StatusGmud statusNovo, string? comentario)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        Papel = papel;
        Acao = acao;
        StatusAnterior = statusAnterior;
        StatusNovo = statusNovo;
        Comentario = comentario;
        Data = DateTime.UtcNow;
    }
}
