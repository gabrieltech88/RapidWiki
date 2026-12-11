using System.Text.Json;
using MediatR;

namespace RapidWiki.Application.MapasMentais;

public sealed record LeituraColaborativa(Guid? RevisaoId, long Versao, bool Autorizado, string? Titulo,
    string? Descricao, string? Conteudo, IReadOnlyList<Guid> DepartamentosIds);
public sealed record EditorColaborativo(string Nome, bool Admin);
public sealed record AlteracaoColaborativa(string Colecao, Guid Id, JsonElement? Antes, JsonElement? Depois);
public sealed record OperacaoColaborativa(Guid Id, long VersaoEsperada, string Tipo,
    IReadOnlyList<AlteracaoColaborativa> Alteracoes);
public sealed record SessaoColaborativa(Guid MapaId, Guid RevisaoId, long Versao, string Nome,
    DadosColaborativos Dados);
public sealed record DadosColaborativos(string Titulo, string Descricao, IReadOnlyList<Guid> DepartamentosIds,
    DocumentoMapaMental Conteudo);

public sealed record ConsultarSessaoColaborativa(Guid UsuarioId, Guid MapaId, Guid RevisaoId)
    : IRequest<SessaoColaborativa>;
public sealed record AplicarOperacaoColaborativa(Guid UsuarioId, Guid MapaId, Guid RevisaoId,
    OperacaoColaborativa Operacao, IReadOnlySet<Guid> Bloqueados) : IRequest<OperacaoPersistida>;
public sealed record OperacaoPersistida(Guid Id, long VersaoAnterior, long Versao, bool Duplicada);

// Used inside the API only; content is projected for an authorized recipient before sending.
public sealed record ProjetarAlteracaoColaborativa(Guid UsuarioId, Guid MapaId, Guid RevisaoId,
    Guid OperacaoId, long VersaoAnterior, IReadOnlyList<AlteracaoColaborativa> Filtro) : IRequest<EventoColaborativo>;
public sealed record ProjecaoEntidade(string Colecao, Guid Id, JsonElement? Valor);
public sealed record EventoColaborativo(Guid Id, long VersaoAnterior, long Versao, IReadOnlyList<ProjecaoEntidade> Alteracoes);
