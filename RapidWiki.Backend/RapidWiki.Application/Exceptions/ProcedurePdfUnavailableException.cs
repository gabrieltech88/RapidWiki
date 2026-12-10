namespace RapidWiki.Application.Exceptions;

public sealed class ProcedurePdfUnavailableException()
    : Exception("A exportação de PDF está temporariamente indisponível.")
{
}
