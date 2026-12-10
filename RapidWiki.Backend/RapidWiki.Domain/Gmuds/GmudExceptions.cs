namespace RapidWiki.Domain.Gmuds;

/// <summary>
/// A operação não é permitida no estado atual da GMUD ou recebeu dados inválidos.
/// </summary>
public class GmudOperacaoInvalidaException : Exception
{
    public GmudOperacaoInvalidaException(string message) : base(message)
    {
    }
}

/// <summary>
/// Uma ou mais regras de bloqueio da etapa ficaram em erro. <see cref="Regras"/> traz todas as regras avaliadas.
/// </summary>
public class GmudRegraException : Exception
{
    public IReadOnlyList<RegraResultado> Regras { get; }

    public GmudRegraException(IReadOnlyList<RegraResultado> regras)
        : base("A GMUD não atende às regras da etapa.")
    {
        Regras = regras;
    }
}
