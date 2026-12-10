using MediatR;

namespace RapidWiki.Application.ExportarProcedimentoPdf;

public record ExportarProcedimentoPdfRequest(Guid Id, string RequestOrigin) : IRequest<ExportarProcedimentoPdfResult>;

public record ExportarProcedimentoPdfResult(byte[] Content, string FileName);
