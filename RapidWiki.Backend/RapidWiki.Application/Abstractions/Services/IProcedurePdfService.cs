using RapidWiki.Application.GetProcedimentoById;

namespace RapidWiki.Application.Interfaces;

public interface IProcedurePdfService
{
    Task<byte[]> GenerateAsync(GetProcedimentoByIdResult procedure, string requestOrigin, CancellationToken cancellationToken);
}
