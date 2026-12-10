using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MediatR;
using RapidWiki.Application.GetProcedimentoById;
using RapidWiki.Application.Interfaces;

namespace RapidWiki.Application.ExportarProcedimentoPdf;

public class ExportarProcedimentoPdfHandler(ISender sender, IProcedurePdfService pdfService)
    : IRequestHandler<ExportarProcedimentoPdfRequest, ExportarProcedimentoPdfResult>
{
    public async Task<ExportarProcedimentoPdfResult> Handle(
        ExportarProcedimentoPdfRequest request, CancellationToken cancellationToken)
    {
        var procedure = await sender.Send(new GetProcedimentoByIdRequest(request.Id), cancellationToken);
        var pdf = await pdfService.GenerateAsync(procedure, request.RequestOrigin, cancellationToken);
        return new ExportarProcedimentoPdfResult(pdf, GetFileName(procedure.Titulo));
    }

    private static string GetFileName(string title)
    {
        const string invalid = "<>:\"/\\|?*";
        var name = new StringBuilder();
        foreach (var rune in title.Trim().EnumerateRunes().Take(120))
        {
            var category = Rune.GetUnicodeCategory(rune);
            name.Append(category is UnicodeCategory.Control or UnicodeCategory.Format ||
                        (rune.IsAscii && invalid.Contains((char)rune.Value)) ? "-" : rune.ToString());
        }

        var stem = name.ToString().Trim(' ', '.', '-');
        if (stem.Length == 0)
            stem = "procedimento";
        if (Regex.IsMatch(stem, @"^(?:CON|PRN|AUX|NUL|COM[1-9¹²³]|LPT[1-9¹²³])(?:\s*\.|$)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            stem = $"procedimento-{stem}";

        return $"{stem}.pdf";
    }
}
