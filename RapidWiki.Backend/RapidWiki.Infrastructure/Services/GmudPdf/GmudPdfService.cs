using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RapidWiki.Application.Exceptions;
using RapidWiki.Application.Gmuds;
using RapidWiki.Application.Interfaces;
using RapidWiki.Infrastructure.Services.ProcedurePdf;

namespace RapidWiki.Infrastructure.Services.GmudPdf;

internal sealed class GmudPdfService(IConfiguration configuration, IHostEnvironment environment, ILogger<GmudPdfService> logger)
    : IGmudPdfService
{
    private static readonly SemaphoreSlim Exports = new(2, 2);

    public byte[] Gerar(GmudDetalheDto gmud, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Exports.Wait(0))
            throw new ProcedurePdfUnavailableException();

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(30));
        var token = deadline.Token;

        try
        {
            QuestPDF.Settings.License = ProcedurePdfService.GetLicense(configuration, environment);
            var layout = new GmudPdfLayout(DateTime.UtcNow, token);
            var pdf = Document.Create(document => document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.PageColor(Colors.White);
                page.MarginHorizontal(15, Unit.Millimetre);
                page.MarginVertical(7, Unit.Millimetre);
                page.DefaultTextStyle(TextStyle.Default.FontFamily("Lato").FontSize(10).FontColor("#232529").LineHeight(1.3f));
                page.Header().Height(19, Unit.Millimetre).Element(ProcedurePdfService.ComposeHeader);
                page.Content().Column(column => layout.Compor(column, gmud));
                page.Footer().PaddingTop(5).Element(ProcedurePdfService.ComposeFooter);
            })).GeneratePdf();

            token.ThrowIfCancellationRequested();
            return pdf;
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogWarning("O QuestPDF não conseguiu gerar o PDF da GMUD ({ErrorType}).", exception.GetType().Name);
            throw new ProcedurePdfUnavailableException();
        }
        finally
        {
            Exports.Release();
        }
    }
}
