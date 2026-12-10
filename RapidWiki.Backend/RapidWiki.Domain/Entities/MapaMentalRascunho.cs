namespace RapidWiki.Domain.Entities;

public class MapaMentalRascunho
{
    public Guid MapaMentalId { get; private set; }
    public Guid Id { get; private set; }
    public Guid EditorId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public string Conteudo { get; private set; } = string.Empty;
    public DateTime CriadoEm { get; private set; }
    public DateTime AtualizadoEm { get; private set; }
    public ICollection<Departamento> Departamentos { get; private set; } = [];

    private MapaMentalRascunho() { }

    internal MapaMentalRascunho(Guid mapaMentalId, Guid editorId, string titulo, string descricao,
        string conteudo, IEnumerable<Departamento> departamentos, DateTime agora)
    {
        Id = Guid.NewGuid();
        MapaMentalId = mapaMentalId;
        CriadoEm = agora;
        Atualizar(editorId, titulo, descricao, conteudo, departamentos, agora);
    }

    internal void AtualizarConteudo(Guid editorId, string conteudo, DateTime agora)
    {
        EditorId = editorId;
        Conteudo = conteudo;
        AtualizadoEm = agora;
    }

    internal void Atualizar(Guid editorId, string titulo, string descricao, string conteudo,
        IEnumerable<Departamento> departamentos, DateTime agora)
    {
        EditorId = editorId;
        Titulo = titulo;
        Descricao = descricao;
        Conteudo = conteudo;
        AtualizadoEm = agora;
        Departamentos.Clear();
        foreach (var departamento in departamentos)
            Departamentos.Add(departamento);
    }
}
