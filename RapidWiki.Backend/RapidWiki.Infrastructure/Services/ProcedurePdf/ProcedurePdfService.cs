using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using RapidWiki.Application.GetProcedimentoById;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Infrastructure.Services.ProcedurePdf;

internal sealed class ProcedurePdfService(
    ChromiumPdfBrowser browser, IImageStorageService storage, IConfiguration configuration)
    : IProcedurePdfService
{
    private const string ResourcePrefix = "RapidWiki.Infrastructure.Services.ProcedurePdf.";
    private const string PrintFrame =
        "width:100%;margin:0 15mm;display:flex;justify-content:space-between;align-items:center;" +
        "font:8.5pt Arial,sans-serif;color:#454952;box-sizing:border-box";
    private static readonly Lazy<string> Styles = new(() =>
    {
        using var reader = new StreamReader(OpenResource("procedure-pdf.css"));
        return reader.ReadToEnd();
    });
    private static readonly Lazy<string> Header = new(() =>
    {
        using var logo = OpenResource("logo_rapid.png");
        using var output = new MemoryStream();
        logo.CopyTo(output);
        var encodedLogo = Convert.ToBase64String(output.ToArray());
        return $"""
            <div style="{PrintFrame};padding-bottom:2mm;border-bottom:1px solid #e5a928">
                <img src="data:image/png;base64,{encodedLogo}" alt="Rapid Fibra"
                    style="display:block;width:36mm;height:auto">
                <div style="text-align:right;line-height:1.3">
                    <strong style="color:#232529;font-size:10pt">RapidWiki</strong><br>Documentação interna
                </div>
            </div>
            """;
    });
    private static readonly string Footer = $"""
        <div style="{PrintFrame};padding-top:2mm;border-top:1px solid #dddfe4">
            <span>Rapid Fibra · Uso interno</span>
            <span>Página <span class="pageNumber"></span> de <span class="totalPages"></span></span>
        </div>
        """;

    public Task<byte[]> GenerateAsync(GetProcedimentoByIdResult procedure, string requestOrigin, CancellationToken cancellationToken) =>
        browser.RenderAsync(async (page, token) =>
        {
            var origin = configuration["ProcedurePdf:PublicBaseUrl"] ?? requestOrigin;
            var content = new ProcedurePdfContent(storage, new Uri(origin, UriKind.Absolute), token);
            var body = await content.RenderAsync(procedure.Conteudo);
            var html = BuildDocument(procedure, body);
            await page.RouteAsync("**/*", route =>
            {
                var image = route.Request.Method == "GET" ? content.GetImageResource(route.Request.Url) : null;
                return image is null ? route.AbortAsync() : route.FulfillAsync(new RouteFulfillOptions
                {
                    BodyBytes = image.Bytes,
                    ContentType = image.ContentType,
                });
            }).WaitAsync(token);

            await page.SetContentAsync(html, new PageSetContentOptions
            {
                WaitUntil = WaitUntilState.Load,
                Timeout = 15_000,
            }).WaitAsync(token);
            return await page.PdfAsync(new PagePdfOptions
            {
                Format = "A4",
                Landscape = false,
                DisplayHeaderFooter = true,
                HeaderTemplate = Header.Value,
                FooterTemplate = Footer,
                PrintBackground = true,
                Margin = new Margin { Top = "25mm", Bottom = "20mm", Left = "15mm", Right = "15mm" },
            }).WaitAsync(token);
        }, cancellationToken);

    private static string BuildDocument(GetProcedimentoByIdResult procedure, string body)
    {
        var title = ProcedurePdfContent.Encode(procedure.Titulo);
        var description = string.IsNullOrWhiteSpace(procedure.Descricao) ? "" :
            $"<p class=\"description\">{ProcedurePdfContent.Encode(procedure.Descricao)}</p>";
        var departments = string.Join(", ", procedure.Departamentos.Select(item => item.Nome));
        var date = procedure.AtualizadoEm.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        return $"""
            <!doctype html>
            <html lang="pt-BR">
            <head>
              <meta charset="utf-8">
              <meta http-equiv="Content-Security-Policy"
                content="default-src 'none'; style-src 'unsafe-inline'; img-src {ProcedurePdfContent.ImageOrigin}; base-uri 'none'; form-action 'none'">
              <title>{title}</title>
              <style>{Styles.Value}</style>
            </head>
            <body>
              <header>
                <h1 class="procedure-title">{title}</h1>
                {description}
                <div class="details">
                  <div><strong>Departamentos</strong> · {ProcedurePdfContent.Encode(departments.Length > 0 ? departments : "—")}</div>
                  <div><strong>Autor</strong> · {ProcedurePdfContent.Encode(procedure.Autor.Nome)}</div>
                  <div><strong>Última atualização</strong> · {date}</div>
                </div>
              </header>
              <main>{body}</main>
            </body>
            </html>
            """;
    }

    private static Stream OpenResource(string name) =>
        typeof(ProcedurePdfService).Assembly.GetManifestResourceStream(ResourcePrefix + name)
        ?? throw new InvalidOperationException("Recurso do modelo de PDF ausente.");
}
