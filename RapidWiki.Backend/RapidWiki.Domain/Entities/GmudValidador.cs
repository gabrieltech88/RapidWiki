using RapidWiki.Domain.Enums;

namespace RapidWiki.Domain.Entities;

/// <summary>
/// Editor ou Admin apontado na GMUD para validar o plano antes da execução e comentar a execução depois.
/// </summary>
public class GmudValidador
{
    public Guid Id { get; private set; }
    public Guid GmudId { get; private set; }

    public Guid UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;

    public StatusValidacao StatusValidacao { get; private set; }
    public string? ObservacaoValidacao { get; private set; }
    public DateTime? ValidadoEm { get; private set; }

    public StatusAvaliacao StatusAvaliacao { get; private set; }
    public string? ComentarioAvaliacao { get; private set; }
    public DateTime? AvaliadoEm { get; private set; }

    private GmudValidador()
    {
    }

    internal GmudValidador(Guid usuarioId)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        StatusValidacao = StatusValidacao.Pendente;
        StatusAvaliacao = StatusAvaliacao.Pendente;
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

    internal void RegistrarAvaliacao(StatusAvaliacao status, string comentario)
    {
        StatusAvaliacao = status;
        ComentarioAvaliacao = comentario;
        AvaliadoEm = DateTime.UtcNow;
    }
}
