using System.Globalization;
using AngleSharp.Dom;
using QuestPDF.Drawing.Exceptions;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using IElement = AngleSharp.Dom.IElement;
using QuestPDF.Elements.Table;

namespace RapidWiki.Infrastructure.Services.ProcedurePdf;

internal sealed class ProcedurePdfLayout(ProcedurePdfContent content, CancellationToken cancellationToken) : IDisposable
{
    private const string CheckboxOutline = """<rect x="1" y="1" width="8" height="8" fill="none" stroke="#454952" stroke-width="0.8"/>""";
    private const string CheckboxTick = """<path d="M2.6 5.2 L4.2 6.8 L7.5 3.4" fill="none" stroke="#232529" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>""";

    private static readonly TextStyle Code = TextStyle.Default.FontFamily("DejaVu Sans Mono", "Menlo", "Lato")
        .FontSize(9.45f).FontColor("#262834");

    private readonly Dictionary<string, Image?> _images = new(StringComparer.Ordinal);

    public void Dispose()
    {
        foreach (var image in _images.Values)
            image?.Dispose();
    }

    public void Compose(ColumnDescriptor column, IEnumerable<INode> nodes, bool compact = false)
    {
        var flow = nodes.ToArray();
        var inline = new List<INode>();
        for (var index = 0; index < flow.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (flow[index] is not IElement element || !IsBlock(element.LocalName))
            {
                inline.Add(flow[index]);
                continue;
            }

            FlushInline();
            var next = NextContent(flow, index);
            var following = next < flow.Length ? flow[next] as IElement : null;
            var isHeading = IsHeading(element.LocalName);
            if (isHeading && following is not null && IsBlock(following.LocalName) &&
                following.LocalName != "hr" && !IsHeading(following.LocalName))
            {
                var afterIntro = NextContent(flow, next);
                var content = following.LocalName == "p" && afterIntro < flow.Length
                    ? flow[afterIntro] as IElement
                    : null;
                var body = content?.LocalName is "table" or "ul" or "ol" or "pre" or "blockquote" or "img"
                    ? content : null;

                // Reserve room for the opening only. The grouped content can continue on later pages.
                column.Item().EnsureSpace((body ?? following).LocalName == "table" ? 105 : body is null ? 52 : 80)
                    .Column(opening =>
                    {
                        ComposeBlock(opening, element, compact);
                        ComposeBlock(opening, following, compact);
                        if (body is not null)
                            ComposeBlock(opening, body, compact);
                    });
                index = body is null ? next : afterIntro;
            }
            else if (element.LocalName == "p" && following?.LocalName == "table")
            {
                column.Item().EnsureSpace(78).Column(opening =>
                {
                    ComposeParagraph(opening, element, compact);
                    ComposeBlock(opening, following, compact);
                });
                index = next;
            }
            else
            {
                ComposeBlock(column, element, compact);
            }
        }

        FlushInline();

        void FlushInline()
        {
            if (inline.Any(node => node is IElement || !string.IsNullOrWhiteSpace(node.TextContent)))
                Paragraph(column.Item(), inline, null);
            inline.Clear();
        }
    }

    private static int NextContent(INode[] nodes, int index)
    {
        do
        {
            index++;
        }
        while (index < nodes.Length && nodes[index] is not IElement &&
            string.IsNullOrWhiteSpace(nodes[index].TextContent));

        return index;
    }

    private static bool IsHeading(string tag) => tag is "h1" or "h2" or "h3" or "h4" or "h5" or "h6";

    private static bool IsBlock(string tag) => tag is "p" or "h1" or "h2" or "h3" or "h4" or "h5" or "h6"
        or "ul" or "ol" or "blockquote" or "pre" or "hr" or "table" or "img";

    private void ComposeBlock(ColumnDescriptor column, IElement element, bool compact)
    {
        switch (element.LocalName)
        {
            case "p":
                ComposeParagraph(column, element, compact);
                break;
            case "h1" or "h2" or "h3" or "h4" or "h5" or "h6":
                var size = element.LocalName switch { "h1" => 19f, "h2" => 15f, "h3" => 12.5f, _ => 11f };
                Paragraph(column.Item().EnsureSpace(33).PaddingTop(2.5f).PaddingBottom(4)
                    .DefaultTextStyle(x => x.FontSize(size).Bold().LineHeight(1.22f)), element.ChildNodes, element);
                break;
            case "ul" or "ol":
                ComposeList(column.Item().PaddingBottom(6), element);
                break;
            case "blockquote":
                column.Item().PaddingBottom(8).BorderLeft(1.5f).BorderColor("#f5a400").PaddingLeft(8)
                    .DefaultTextStyle(x => x.FontColor("#424650")).Column(nested => Compose(nested, element.ChildNodes));
                break;
            case "pre":
                column.Item().PaddingBottom(8).Background("#f3f4f6").Border(0.6f).BorderColor("#e2e4e8")
                    .PaddingVertical(7).PaddingHorizontal(8)
                    .Text(element.TextContent.Replace("\t", "    ")).Style(Code.LineHeight(1.5f));
                break;
            case "hr":
                column.Item().PaddingVertical(9).LineHorizontal(0.7f).LineColor("#dddfe4");
                break;
            case "img":
                ComposeImage(column.Item().PaddingTop(3).PaddingBottom(6), element);
                break;
            case "table":
                ComposeTable(column.Item().PaddingBottom(8), element);
                break;
        }
    }

    private void ComposeParagraph(ColumnDescriptor column, IElement paragraph, bool compact)
    {
        var inline = new List<INode>();
        var rendered = false;
        foreach (var child in paragraph.ChildNodes)
        {
            var image = child as IElement;
            if (image?.LocalName == "a" && image.ChildNodes.Length == 1)
                image = image.FirstElementChild;

            if (image?.LocalName != "img")
            {
                inline.Add(child);
                continue;
            }

            if (inline.Any(node => node is IElement || !string.IsNullOrWhiteSpace(node.TextContent)))
                Paragraph(column.Item(), inline, paragraph);
            inline.Clear();

            var item = column.Item().PaddingBottom(4);
            if (Link(child as IElement) is { } url)
                item = item.Hyperlink(url);
            ComposeImage(item, image);
            rendered = true;
        }

        if (inline.Count > 0 || !rendered)
            Paragraph(column.Item(), inline, paragraph);
        column.Item().Height(compact ? 2 : 7);
    }

    private void ComposeList(IContainer container, IElement list)
    {
        var ordered = list.LocalName == "ol";
        var index = (long)Number(list, "start", 1, int.MaxValue);
        container.Column(column =>
        {
            foreach (var item in list.Children.Where(child => child.LocalName == "li"))
            {
                var task = item.QuerySelector(".task-box") ?? item.QuerySelector("input[type=checkbox]");
                if (task is not null && task.Closest("li") != item)
                    task = null;

                var label = ordered ? $"{index++}." : "•";
                column.Item().Row(row =>
                {
                    var marker = row.ConstantItem(ordered ? 24 : 14).AlignRight();
                    if (task is null)
                        marker.Text(label).FontSize(9);
                    else
                    {
                        var tick = task.HasAttribute("checked") || task.TextContent == "☑" ? CheckboxTick : "";
                        marker.PaddingTop(3).Width(8).Height(8)
                            .Svg($"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 10 10">{CheckboxOutline}{tick}</svg>""");
                    }
                    row.RelativeItem().PaddingLeft(5).Column(nested =>
                        Compose(nested, item.ChildNodes.Where(child => child != task), compact: true));
                });
            }
        });
    }

    private static void Paragraph(IContainer container, IEnumerable<INode> nodes, IElement? element)
    {
        container.Text(text =>
        {
            switch (StyleValue(element, "text-align"))
            {
                case "right": text.AlignRight(); break;
                case "center": text.AlignCenter(); break;
                case "justify": text.Justify(); break;
            }

            foreach (var node in nodes)
                Inline(text, node, TextStyle.Default, null);
        });
    }

    private static void Inline(TextDescriptor text, INode node, TextStyle style, string? link)
    {
        if (node is not IElement element)
        {
            if (node is IText && node.TextContent.Length > 0)
            {
                var span = link is null ? text.Span(node.TextContent) : text.Hyperlink(node.TextContent, link);
                span.Style(style);
            }
            return;
        }

        if (element.LocalName == "input" || element.ClassList.Contains("task-box"))
            return;
        if (element.LocalName == "br")
        {
            text.Span("\n");
            return;
        }

        style = element.LocalName switch
        {
            "strong" or "b" => style.Bold(),
            "em" or "i" => style.Italic(),
            "u" => style.Underline(),
            "s" or "del" => style.Strikethrough(),
            "sub" => style.Subscript(),
            "sup" => style.Superscript(),
            "code" => style.FontFamily("DejaVu Sans Mono", "Menlo", "Lato")
                .FontSize(9.45f).FontColor("#262834").BackgroundColor("#f3f4f6"),
            "a" => style.Underline().FontColor("#904500"),
            _ => style,
        };

        if (ProcedurePdfColor.Parse(StyleValue(element, "color")) is { } color)
            style = style.FontColor(color);
        if (ProcedurePdfColor.Parse(StyleValue(element, "background-color")) is { } background)
            style = style.BackgroundColor(background);
        else if (element.LocalName == "mark")
            style = style.BackgroundColor("#fef08a");
        if (element.ClassList.Contains("missing-image"))
            style = style.FontSize(9.25f).Italic().FontColor("#595e68");

        link = Link(element) ?? link;
        foreach (var child in element.ChildNodes)
            Inline(text, child, style, link);
    }

    private void ComposeImage(IContainer container, IElement element)
    {
        if (GetImage(element.GetAttribute("src") ?? "") is not { } image)
        {
            container.Text($"[Imagem indisponível: {element.GetAttribute("alt")}]")
                .FontSize(9.25f).Italic().FontColor("#595e68");
            return;
        }

        var width = Number(element, "width", 680, 32767) * 0.75f;
        var height = Number(element, "height", 1000, 32767) * 0.75f;
        container = element.GetAttribute("data-align") switch
        {
            "center" => container.AlignCenter(),
            "right" => container.AlignRight(),
            _ => container.AlignLeft(),
        };
        container = container.MaxWidth(width).MaxHeight(Math.Min(height, 205f * 72 / 25.4f));
        if (element.HasAttribute("width") && element.HasAttribute("height"))
        {
            container.AspectRatio(width / height, AspectRatioOption.FitArea)
                .Image(image).FitUnproportionally().WithCompressionQuality(ImageCompressionQuality.High);
        }
        else
        {
            container.Image(image).FitArea().WithCompressionQuality(ImageCompressionQuality.High);
        }
    }

    private Image? GetImage(string key)
    {
        if (_images.TryGetValue(key, out var image))
            return image;
        if (content.GetImageBytes(key) is not { } bytes)
            return null;

        try
        {
            image = Image.FromBinaryData(bytes);
        }
        catch (DocumentComposeException)
        {
            // A valid format signature does not guarantee that the image payload can be decoded.
        }

        return _images[key] = image;
    }

    private void ComposeTable(IContainer container, IElement element)
    {
        var header = element.Children.Where(group => group.LocalName == "thead").SelectMany(group => group.Children);
        var body = element.Children.Where(group => group.LocalName is "tbody" or "tfoot").SelectMany(group => group.Children);
        var headerCells = PlaceCells(header.ToArray());
        var bodyCells = PlaceCells(body.ToArray());
        var width = headerCells.Concat(bodyCells).Select(cell => cell.Column + cell.ColumnSpan - 1).DefaultIfEmpty().Max();
        if (width == 0)
            return;

        container.DefaultTextStyle(x => x.FontSize(9.5f)).Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                for (var index = 0; index < width; index++)
                    columns.RelativeColumn();
            });

            if (headerCells.Count > 0)
                table.Header(part => RenderCells(headerCells, part.Cell));
            RenderCells(bodyCells, table.Cell);
        });
    }

    private void RenderCells(List<TableCell> cells, Func<ITableCellContainer> next)
    {
        foreach (var cell in cells)
        {
            var container = next().Row(cell.Row).Column(cell.Column).RowSpan(cell.RowSpan).ColumnSpan(cell.ColumnSpan)
                .Border(0.45f).BorderColor("#d6d8de");
            if (cell.Element.LocalName == "th")
                container = container.Background("#ffefe0").DefaultTextStyle(x => x.Bold());
            container.PaddingVertical(4).PaddingHorizontal(5)
                .Column(column => Compose(column, cell.Element.ChildNodes, compact: true));
        }
    }

    private static List<TableCell> PlaceCells(IElement[] rows)
    {
        var cells = new List<TableCell>();
        var occupiedUntil = new List<int>();
        for (var row = 0; row < rows.Length; row++)
        {
            var column = 0;
            foreach (var cell in rows[row].Children.Where(item => item.LocalName is "td" or "th"))
            {
                var rowSpan = Number(cell, "rowspan", 1, rows.Length - row);
                var columnSpan = Number(cell, "colspan", 1, 1000);
                for (var offset = 0; offset < columnSpan; offset++)
                {
                    if (column + offset >= occupiedUntil.Count)
                        occupiedUntil.Add(0);
                    if (occupiedUntil[column + offset] > row)
                    {
                        column += offset + 1;
                        offset = -1;
                    }
                }

                for (var offset = 0; offset < columnSpan; offset++)
                    occupiedUntil[column + offset] = row + rowSpan;
                cells.Add(new TableCell((uint)row + 1, (uint)column + 1, (uint)rowSpan, (uint)columnSpan, cell));
                column += columnSpan;
            }
        }

        return cells;
    }

    private sealed record TableCell(uint Row, uint Column, uint RowSpan, uint ColumnSpan, IElement Element);

    private static string? Link(IElement? element) =>
        element?.LocalName == "a" && Uri.TryCreate(element.GetAttribute("href"), UriKind.Absolute, out var uri)
            && uri.Scheme is "http" or "https" or "mailto" ? uri.AbsoluteUri : null;

    private static int Number(IElement element, string attribute, int fallback, int maximum) =>
        int.TryParse(element.GetAttribute(attribute), NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > 0
            ? Math.Min(number, maximum) : fallback;

    private static string? StyleValue(IElement? element, string property) => element?.GetAttribute("style")?
        .Split(';').Select(rule => rule.Split(':', 2, StringSplitOptions.TrimEntries))
        .LastOrDefault(pair => pair.Length == 2 && pair[0].Equals(property, StringComparison.OrdinalIgnoreCase))?[1];
}
