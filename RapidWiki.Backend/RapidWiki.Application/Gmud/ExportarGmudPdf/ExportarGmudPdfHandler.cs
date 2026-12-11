using MediatR;
using RapidWiki.Application.GetGmudById;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.ExportarGmudPdf;

public class ExportarGmudPdfHandler(ISender sender, IGmudPdfService pdfService)
    : IRequestHandler<ExportarGmudPdfRequest, ExportarGmudPdfResult>
{
    public async Task<ExportarGmudPdfResult> Handle(ExportarGmudPdfRequest request, CancellationToken cancellationToken)
    {
        var gmud = await sender.Send(new GetGmudByIdRequest(request.Id), cancellationToken);
        var nome = gmud.Codigo ?? $"GMUD-rascunho-{gmud.Id:N}";
        return new ExportarGmudPdfResult(pdfService.Gerar(gmud, cancellationToken), $"{nome}.pdf");
    }
}
