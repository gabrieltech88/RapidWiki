namespace RapidWiki.Domain.Entities;

/// <summary>
/// Usuário da wiki envolvido diretamente na manutenção. Opera a execução no sistema junto com o responsável técnico.
/// </summary>
public class GmudExecutor
{
    public Guid Id { get; private set; }
    public Guid GmudId { get; private set; }

    public Guid UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;

    private GmudExecutor()
    {
    }

    internal GmudExecutor(Guid usuarioId)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
    }
}
