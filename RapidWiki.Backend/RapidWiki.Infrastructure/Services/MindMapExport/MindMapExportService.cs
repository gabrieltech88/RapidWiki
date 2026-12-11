using System.Globalization;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RapidWiki.Application.Exceptions;
using RapidWiki.Application.MapasMentais;
using RapidWiki.Infrastructure.Services.ProcedurePdf;

namespace RapidWiki.Infrastructure.Services.MindMapExport;

internal sealed class MindMapExportService(IConfiguration configuration, IHostEnvironment environment,
    ILogger<MindMapExportService> logger) : IMapaMentalExportService
{
    private static readonly SemaphoreSlim Exports = new(2, 2);
    private const int MaxPagePoints = 12000;

    public ArquivoMapaMental Gerar(MapaMentalParaExportacao mapa, ExportarMapaMental opcoes, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (!Exports.Wait(0)) throw new ProcedurePdfUnavailableException();

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromSeconds(30));
        try
        {
            var graphic = new MindMapSvg(mapa.Conteudo, opcoes.Fundo).Render(deadline.Token);
            var filename = FileName(mapa.Titulo);
            if (opcoes.Formato == "svg")
                return new(Encoding.UTF8.GetBytes(graphic.Svg), "image/svg+xml", $"{filename}.svg");

            var size = PageSize(graphic, opcoes);
            var date = DateTime.UtcNow.ToString("dd/MM/yyyy 'às' HH:mm 'UTC'", CultureInfo.GetCultureInfo("pt-BR"));
            var metadata = new[] { $"Autor · {mapa.Autor}", $"Departamentos · {string.Join(", ", mapa.Departamentos)}",
                $"Exportado em · {date}" };
            var description = string.Join(" ", mapa.Descricao.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            var usableWidth = size.Width - 72;
            var detailsHeight = 24 * EstimatedLines(mapa.Titulo, 20)
                + (description.Length == 0 ? 0 : 12 * EstimatedLines(description, 10) + 4)
                + metadata.Sum(detail => 12 * EstimatedLines(detail, 9)) + 28;
            var separateDetails = detailsHeight > size.Height * .42;
            var usableHeight = size.Height - 134 - (separateDetails ? 0 : detailsHeight);
            var scale = Math.Min(usableWidth / graphic.Width, usableHeight / graphic.Height);
            if (scale * graphic.SmallestFont < 5)
                throw MapaMentalException.Invalido(opcoes.Papel == "ajustado"
                    ? "O mapa excede o limite de legibilidade da página ajustada. Use PNG."
                    : "O mapa ficaria ilegível nesse papel. Selecione A3 ou uma página ajustada ao conteúdo.");

            QuestPDF.Settings.License = ProcedurePdfService.GetLicense(configuration, environment);
            var pdf = Document.Create(container =>
            {
                if (separateDetails) container.Page(page =>
                {
                    ConfigurePage(page);
                    page.Header().Height(52).Element(ProcedurePdfService.ComposeHeader);
                    page.Content().Element(ComposeDetails);
                });
                container.Page(page =>
                {
                    ConfigurePage(page);
                    page.Header().Column(header =>
                    {
                        header.Item().Height(52).Element(ProcedurePdfService.ComposeHeader);
                        if (separateDetails) header.Item().PaddingTop(8).Text(mapa.Titulo).Bold().FontSize(16);
                        else header.Item().Element(ComposeDetails);
                    });
                    page.Content().PaddingVertical(8).AlignCenter().AlignMiddle().Svg(graphic.Svg).FitArea();
                });
            }).GeneratePdf();

            int EstimatedLines(string value, int font) =>
                Math.Max(1, (int)Math.Ceiling(value.Length * font * .68 / usableWidth));

            void ConfigurePage(PageDescriptor page)
            {
                page.Size(size);
                page.PageColor(Colors.White);
                page.MarginHorizontal(36);
                page.MarginVertical(18);
                page.DefaultTextStyle(style => style.FontFamily("Lato").FontSize(10).FontColor("#232529"));
                page.Footer().Height(30).AlignBottom().Element(ProcedurePdfService.ComposeFooter);
            }

            void ComposeDetails(IContainer container) =>
                container.Column(details =>
                {
                    details.Item().PaddingTop(8).Text(mapa.Titulo).Bold().FontSize(20);
                    if (description.Length > 0) details.Item().PaddingTop(4).Text(description);
                    details.Item().PaddingTop(8).PaddingBottom(10).BorderBottom(0.6f).BorderColor("#dddfe4")
                        .DefaultTextStyle(style => style.FontSize(9).FontColor("#454952")).Column(list =>
                        {
                            list.Spacing(3);
                            foreach (var detail in metadata) list.Item().Text(detail);
                        });
                });

            deadline.Token.ThrowIfCancellationRequested();
            return new(pdf, "application/pdf", $"{filename}.pdf");
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning("A exportação de mapa mental atingiu o limite de tempo.");
            throw new ProcedurePdfUnavailableException();
        }
        catch (Exception error) when (error is not (MapaMentalException or OperationCanceledException))
        {
            ct.ThrowIfCancellationRequested();
            logger.LogWarning("Falha na geração do mapa mental ({ErrorType}).", error.GetType().Name);
            throw new ProcedurePdfUnavailableException();
        }
        finally
        {
            Exports.Release();
        }
    }

    private static PageSize PageSize(MindMapSvg.Graphic graphic, ExportarMapaMental options)
    {
        if (options.Papel == "ajustado")
        {
            var width = (float)Math.Clamp(graphic.Width * .75 + 72, 595, MaxPagePoints);
            var height = (float)Math.Clamp(graphic.Height * .75 + 210, 500, MaxPagePoints);
            return new PageSize(width, height);
        }

        var size = options.Papel == "a3" ? PageSizes.A3 : PageSizes.A4;
        var landscape = options.Orientacao == "paisagem" || options.Orientacao == "auto" && graphic.Width > graphic.Height;
        return landscape ? size.Landscape() : size;
    }

    private static string FileName(string title)
    {
        var clean = new StringBuilder();
        foreach (var character in title.Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(character)) clean.Append(char.ToLowerInvariant(character));
            else if (char.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark &&
                clean.Length > 0 && clean[^1] != '-') clean.Append('-');
            if (clean.Length >= 96) break;
        }
        var name = clean.ToString().TrimEnd('-');
        return name.Length == 0 ? "mapa-mental" : name;
    }
}
