using MediatR;

namespace RapidWiki.Application.ExportarGmudPdf;

public record ExportarGmudPdfRequest(Guid Id) : IRequest<ExportarGmudPdfResult>;

public record ExportarGmudPdfResult(byte[] Content, string FileName);
