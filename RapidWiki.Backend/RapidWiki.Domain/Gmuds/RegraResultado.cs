namespace RapidWiki.Domain.Gmuds;

public enum EtapaRegra
{
    Envio,
    Validacao,
    Aprovacao,
    Encerramento,
    Conclusao
}

public enum SituacaoRegra
{
    Ok,
    Erro,
    Alerta,
    NaoAplicavel
}

/// <summary>
/// Resultado de uma regra de validação da GMUD. Somente <see cref="SituacaoRegra.Erro"/> bloqueia a transição.
/// </summary>
public sealed record RegraResultado(
    string Codigo,
    EtapaRegra Etapa,
    string Descricao,
    SituacaoRegra Situacao,
    string? Mensagem = null)
{
    public bool Bloqueia => Situacao == SituacaoRegra.Erro;
}
