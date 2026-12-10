using System.Text.Json;
using System.Text.Json.Nodes;

namespace RapidWiki.Application.MapasMentais;

internal sealed class ColaboracaoPatch(DadosColaborativos atual, DadosColaborativos visivel)
{
    private readonly JsonObject _documento = Objeto(atual.Conteudo);
    private readonly JsonObject _visivel = Objeto(visivel.Conteudo);
    private readonly JsonObject _dados = Metadados(atual);
    private static JsonObject Objeto<T>(T value) => JsonNode.Parse(DocumentoMapaMentalJson.Elemento(value).GetRawText())!.AsObject();
    private static JsonObject Metadados(DadosColaborativos dados) =>
        Objeto(new { dados.Titulo, dados.Descricao, dados.DepartamentosIds });

    public DadosColaborativos Aplicar(IReadOnlyList<AlteracaoColaborativa> alteracoes)
    {
        if (alteracoes is not { Count: >= 1 and <= 1202 } ||
            alteracoes.Any(a => a is null) ||
            alteracoes.Select(a => (a.Colecao, a.Id)).Distinct().Count() != alteracoes.Count)
            throw MapaMentalException.Invalido("Operação com alterações inválidas.");

        foreach (var alteracao in alteracoes)
        {
            if (alteracao.Id == Guid.Empty)
            {
                var target = alteracao.Colecao switch
                {
                    "documento" => _documento,
                    "dados" => _dados,
                    _ => throw MapaMentalException.Invalido("Coleção inválida.")
                };
                var permitidos = alteracao.Colecao == "documento"
                    ? new[] { "schemaVersion", "noCentralId" }
                    : new[] { "titulo", "descricao", "departamentosIds" };
                Atualizar(target, target, alteracao, permitidos);
                continue;
            }

            if (alteracao.Colecao is not ("nos" or "conexoes"))
                throw MapaMentalException.Invalido("Coleção inválida.");

            var itens = _documento[alteracao.Colecao]!.AsArray();
            var alvo = Buscar(itens, alteracao.Id);
            if (alteracao.Antes is null)
            {
                if (alvo is not null) throw MapaMentalException.Conflito();
                var novo = Parse(alteracao.Depois) ?? throw MapaMentalException.Invalido("Inserção sem valor.");
                if (!JsonNode.DeepEquals(novo["id"], JsonValue.Create(alteracao.Id.ToString())))
                    throw MapaMentalException.Invalido("Identificador inválido.");
                itens.Add(novo);
            }
            else
            {
                var representacao = Buscar(_visivel[alteracao.Colecao]!.AsArray(), alteracao.Id);
                if (alvo is null || representacao is null) throw MapaMentalException.Conflito();
                if (alteracao.Depois is null)
                {
                    if (!Equivalente(representacao, Parse(alteracao.Antes))) throw MapaMentalException.Conflito();
                    itens.Remove(alvo);
                }
                else
                {
                    Atualizar(alvo, representacao, alteracao);
                }
            }
        }

        // The visual schema can evolve forward while a room is active.
        if (_documento["schemaVersion"]?.ToJsonString() == "1" && atual.Conteudo.SchemaVersion == 2)
            _documento["schemaVersion"] = 2;

        var titulo = Texto(_dados["titulo"], 200, obrigatorio: true);
        var descricao = Texto(_dados["descricao"], 2000, obrigatorio: false);
        var ids = (_dados["departamentosIds"] as JsonArray)?.Select(n =>
            Guid.TryParse(n?.ToString(), out var id) ? id : Guid.Empty).ToArray();
        if (ids is not { Length: >= 1 and <= 32 } || ids.Contains(Guid.Empty) || ids.Distinct().Count() != ids.Length)
            throw MapaMentalException.Invalido("Departamentos inválidos.");

        return new DadosColaborativos(titulo, descricao, ids,
            DocumentoMapaMentalJson.Validar(JsonSerializer.SerializeToElement(_documento)));
    }

    private static string Texto(JsonNode? node, int max, bool obrigatorio)
    {
        var valor = node is JsonValue text && text.TryGetValue<string>(out var raw) ? raw.Trim() : null;
        if (valor is null || valor.Length > max || (obrigatorio && valor.Length == 0))
            throw MapaMentalException.Invalido("Título ou descrição inválidos.");
        return valor;
    }

    private static JsonObject? Buscar(JsonArray values, Guid id) =>
        values.OfType<JsonObject>().FirstOrDefault(item => item["id"]?.ToString() == id.ToString());

    private static JsonObject? Parse(JsonElement? json) => json is null ? null
        : json.Value.ValueKind == JsonValueKind.Object && JsonNode.Parse(json.Value.GetRawText()) is JsonObject obj ? obj
        : throw MapaMentalException.Invalido("Alteração deve ser um objeto JSON.");

    private static void Atualizar(JsonObject alvo, JsonObject visivel, AlteracaoColaborativa alteracao,
        string[]? campos = null)
    {
        var antes = Parse(alteracao.Antes);
        var depois = Parse(alteracao.Depois);
        if (antes is null || depois is null || antes.Count == 0 || antes.Count != depois.Count ||
            antes.Any(p => !depois.ContainsKey(p.Key) || p.Key == "id" || (campos is not null && !campos.Contains(p.Key))))
            throw MapaMentalException.Invalido("Campos incompatíveis na operação.");

        foreach (var (campo, esperado) in antes)
        {
            if (!Equivalente(visivel[campo], esperado)) throw MapaMentalException.Conflito();

            if (campo == "procedimentoId" && visivel[campo] is null && alvo[campo] is not null && depois[campo] is null)
                continue; // A projeção não pode revogar uma referência que não foi entregue ao cliente.
            alvo[campo] = depois[campo]?.DeepClone();
        }
    }

    private static bool Equivalente(JsonNode? a, JsonNode? b)
    {
        if (a is JsonObject left && b is JsonObject right)
            return left.All(p => Equivalente(p.Value, right[p.Key])) && right.All(p => Equivalente(left[p.Key], p.Value));
        return JsonNode.DeepEquals(a, b);
    }
}
