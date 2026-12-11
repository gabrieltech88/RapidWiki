using RapidWiki.Application.Gmuds;

namespace RapidWiki.Application.Interfaces;

public interface IGmudPdfService
{
    byte[] Gerar(GmudDetalheDto gmud, CancellationToken cancellationToken);
}
