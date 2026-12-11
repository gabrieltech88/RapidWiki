namespace RapidWiki.Application.Exceptions;

public class GmudNaoEncontradaException : Exception
{
    public GmudNaoEncontradaException() : base("GMUD não encontrada.")
    {
    }
}
