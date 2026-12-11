using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using RapidWiki.Application.MapasMentais;

namespace RapidWiki.Infrastructure.Services.MindMapExport;

internal sealed partial class MindMapSvg(DocumentoMapaMental document, string background)
{
    private sealed record Shape(string Path, double[] Ports, string? Detail);
    private static readonly Lazy<Dictionary<string, Shape>> Shapes = new(() =>
    {
        using var stream = typeof(MindMapSvg).Assembly.GetManifestResourceStream("RapidWiki.MindMapShapes.json")!;
        return JsonSerializer.Deserialize<Dictionary<string, Shape>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    });

    private readonly record struct Point(double X, double Y)
    {
        public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
        public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
        public static Point operator *(Point p, double n) => new(p.X * n, p.Y * n);
        public double Distance(Point b) => double.Hypot(X - b.X, Y - b.Y);
        public override string ToString() => $"{Number(X)} {Number(Y)}";
    }

    internal sealed record Graphic(string Svg, double Width, double Height, double SmallestFont);
    private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";
    private static readonly Point[] Normals = [new(0, -1), new(1, 0), new(0, 1), new(-1, 0)];
    private static readonly string[] Ports = ["topo", "direita", "base", "esquerda"];
    private readonly Dictionary<Guid, NoMapaMental> _nodes = document.Nos.ToDictionary(node => node.Id);
    private readonly List<(int Order, XElement Item)> _elements = [];
    private double _left = double.PositiveInfinity, _top = double.PositiveInfinity;
    private double _right = double.NegativeInfinity, _bottom = double.NegativeInfinity;
    private double _smallestFont = double.PositiveInfinity;
    private bool Dark => background == "escuro";
    private string Surface => Dark ? "#121214" : "#ffffff";
    private string Ink => Dark ? "#f4f4f5" : "#18181b";
    private string Primary => Dark ? "#3b82f6" : "#2563eb";
    private string Border => Dark ? "#6b6b72" : "#a1a1aa";

    [GeneratedRegex(@"[MHVLQCZ]|-?\d+(?:\.\d+)?", RegexOptions.CultureInvariant)]
    private static partial Regex ShapeTokens();

    private static string Number(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
    private static XAttribute Attr(string key, string value) => new(key, value);
    private static XAttribute Attr(string key, double value) => new(key, Number(value));
    private static XElement Tag(string name, params object?[] content) => new(Ns + name, content);
    private static XElement Rect(double x, double y, double width, double height, string color, double radius = 0) =>
        Tag("rect", Attr("x", x), Attr("y", y), Attr("width", width), Attr("height", height),
            Attr("rx", radius), Attr("fill", color));

    public Graphic Render(CancellationToken ct)
    {
        foreach (var connection in document.Conexoes)
        {
            ct.ThrowIfCancellationRequested();
            _elements.Add((connection.Ordem ?? -1, DrawEdge(connection)));
        }
        foreach (var node in document.Nos)
        {
            ct.ThrowIfCancellationRequested();
            _elements.Add((node.Ordem ?? 0, DrawNode(node)));
        }

        if (_elements.Count == 0)
        {
            Include(new(0, 0), 0);
            Include(new(192, 112), 0);
        }
        const double margin = 28;
        var x = Math.Floor(_left - margin);
        var y = Math.Floor(_top - margin);
        var w = Math.Ceiling(_right + margin) - x;
        var h = Math.Ceiling(_bottom + margin) - y;
        var fill = background switch { "transparente" => null, "escuro" => "#0d0d0f", "claro" => "#f7f8fa", _ => "#ffffff" };
        var root = Tag("svg", Attr("width", w), Attr("height", h), Attr("viewBox", $"{new Point(x, y)} {new Point(w, h)}"),
            fill is null ? null : Rect(x, y, w, h, fill), _elements.OrderBy(item => item.Order).Select(item => item.Item));
        return new Graphic(root.ToString(SaveOptions.DisableFormatting), w, h, _smallestFont);
    }

    private void Include(Point point, double padding)
    {
        _left = Math.Min(_left, point.X - padding);
        _top = Math.Min(_top, point.Y - padding);
        _right = Math.Max(_right, point.X + padding);
        _bottom = Math.Max(_bottom, point.Y + padding);
    }

    private static string ShapePath(string path, NoMapaMental node)
    {
        var buffer = new StringBuilder();
        char command = 'M';
        var index = 0;
        foreach (Match token in ShapeTokens().Matches(path))
        {
            if (char.IsLetter(token.Value[0]))
            {
                command = token.Value[0];
                buffer.Append(command);
                index = 0;
                continue;
            }

            var value = double.Parse(token.Value, CultureInfo.InvariantCulture) / 100;
            var horizontal = command == 'H' || (command != 'V' && index % 2 == 0);
            buffer.Append(Number(horizontal ? node.X + value * node.Largura : node.Y + value * node.Altura)).Append(' ');
            index++;
        }
        return buffer.ToString();
    }

    private XElement DrawNode(NoMapaMental node)
    {
        var appearance = node.Aparencia;
        var central = node.Tipo == "central";
        var style = node.Estilo ?? "arredondado";
        var shape = Shapes.Value[style];
        var border = node.CorBorda ?? (central ? Primary : Border);
        var fill = node.CorFundo ?? (central ? (Dark ? "#18253d" : "#eff6ff") : Surface);
        var weight = appearance?.EspessuraBorda ?? 1.5;
        var group = Tag("g", Attr("opacity", appearance?.Opacidade ?? 1));
        Include(new(node.X, node.Y), weight / 2);
        Include(new(node.X + node.Largura, node.Y + node.Altura), weight / 2);
        if (node.Tipo != "texto")
        {
            XElement outline = style is "elipse" or "circulo"
                ? Tag("ellipse", Attr("cx", node.X + node.Largura / 2), Attr("cy", node.Y + node.Altura / 2),
                    Attr("rx", node.Largura * .49), Attr("ry", node.Altura * .49))
                : Tag("path", Attr("d", ShapePath(shape.Path, node)));
            Paint(outline, fill);
            if (shape.Detail is { } detail) Paint(Tag("path", Attr("d", ShapePath(detail, node))), "none");

            void Paint(XElement outline, string fillColor)
            {
                outline.Add(Attr("fill", fillColor), Attr("stroke", border), Attr("stroke-width", weight),
                    Attr("stroke-linejoin", "round"), Dash(appearance?.LinhaBorda, false));
                group.Add(outline);
            }
        }

        var font = appearance?.Fonte ?? 15;
        var widthRatio = style is "triangulo" or "losango" or "hexagono" ? .60 : style is "circulo" or "elipse" ? .76 : 1;
        var ink = node.CorTexto ?? Ink;
        var width = Math.Max(1, node.Largura * widthRatio - (node.Tipo == "texto" ? 6 : 20));
        var height = Math.Max(0, node.Altura * (style == "elipse" ? .76 : 1) - 12);
        var alignment = appearance?.Alinhamento switch { "esquerda" => "start", "direita" => "end", _ => "middle" };
        var icon = node.ProcedimentoId.HasValue;
        var center = new Point(node.X + node.Largura / 2, node.Y + node.Altura * (style == "triangulo" ? .60 : .5));
        var textWidth = Math.Max(1, width - (icon ? 18 : 0));
        var lineHeight = font * 1.16;
        var bold = appearance?.Negrito ?? true;
        var lines = Wrap(node.Texto, textWidth, font, bold).Take((int)(height / lineHeight)).ToList();
        if (lines.Any(line => line.Length > 0)) _smallestFont = Math.Min(_smallestFont, font);
        var left = center.X - width / 2 + (icon ? 18 : 0);
        var textX = alignment switch { "start" => left, "end" => left + textWidth, _ => left + textWidth / 2 };
        var firstBaseline = center.Y - lines.Count * lineHeight / 2 + font * .91;
        for (var i = 0; i < lines.Count; i++)
        {
            var baseline = firstBaseline + i * lineHeight;
            var measure = TextWidth(lines[i], font, bold);
            var start = alignment switch { "start" => textX, "end" => textX - measure, _ => textX - measure / 2 };
            Include(new(start - font * .2, baseline - font), 0);
            Include(new(start + measure + font * .2, baseline + font * .3), 0);
            group.Add(Text(lines[i], textX, baseline, font, ink, alignment,
                bold, appearance?.Italico ?? false, appearance?.Sublinhado ?? false));
        }

        if (icon)
        {
            var x = Math.Clamp(center.X - width / 2, node.X + 1, node.X + node.Largura - 12);
            var y = center.Y - 7;
            group.Add(Tag("path", Attr("transform", $"translate({new Point(x, y)})"),
                Attr("d", "M1 1H8L11 4V13H1Z M7 1V5H11 M3 8H9 M3 10H9"),
                Attr("fill", "none"), Attr("stroke", ink), Attr("stroke-width", 1)));
        }
        return group;
    }

    private static IEnumerable<string> Wrap(string text, double width, double font, bool bold)
    {
        foreach (var paragraph in SafeText(text).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            if (paragraph.Length == 0)
            {
                yield return "";
                continue;
            }

            var starts = StringInfo.ParseCombiningCharacters(paragraph);
            var start = 0;
            while (start < starts.Length)
            {
                var end = start;
                var lastSpace = -1;
                var used = 0d;
                while (end < starts.Length)
                {
                    var position = starts[end];
                    var next = GlyphWidth(paragraph[position]) * font * (bold ? 1.06 : 1);
                    if (used + next > width && end > start) break;
                    used += next;
                    if (end > start && char.IsWhiteSpace(paragraph[position])) lastSpace = end;
                    end++;
                }
                if (end < starts.Length && lastSpace > start) end = lastSpace;
                yield return paragraph[starts[start]..(end < starts.Length ? starts[end] : paragraph.Length)].TrimEnd();
                start = end;
                while (start < starts.Length && char.IsWhiteSpace(paragraph[starts[start]])) start++;
            }
        }
    }

    private static double TextWidth(string text, double font, bool bold = false) =>
        StringInfo.ParseCombiningCharacters(text).Sum(index => GlyphWidth(text[index])) * font * (bold ? 1.06 : 1);

    private static double GlyphWidth(char c)
    {
        if (char.IsWhiteSpace(c)) return .32;
        if ("ilI.,:;!'|".Contains(c)) return .29;
        if ("mwMW@%".Contains(c)) return .92;
        if (char.IsSurrogate(c) || c >= '\u2e80') return 1.15;
        return char.IsUpper(c) ? .73 : .57;
    }

    private static string SafeText(string text)
    {
        var safe = new StringBuilder();
        foreach (var rune in text.EnumerateRunes())
            if (rune.Value is 9 or 10 or 13 || rune.Value >= 32 && rune.Value is not (0xFFFE or 0xFFFF))
                safe.Append(rune.ToString());
        return safe.ToString();
    }

    private static XElement Text(string value, double x, double y, double font, string fill, string alignment,
        bool bold = false, bool italic = false, bool underline = false) =>
        Tag("text", Attr("x", x), Attr("y", y), Attr("font-family", "Arial"), Attr("font-size", font),
            Attr("fill", fill), Attr("text-anchor", alignment), bold ? Attr("font-weight", "bold") : null,
            italic ? Attr("font-style", "italic") : null, underline ? Attr("text-decoration", "underline") : null, SafeText(value));

    private static XAttribute? Dash(string? style, bool edge) => style switch
    {
        "tracejada" => Attr("stroke-dasharray", edge ? "6 5" : "6 4"),
        "pontilhada" => Attr("stroke-dasharray", edge ? "2 5" : "2 3"),
        _ => null,
    };

    private (Point Point, Point Normal) Endpoint(Guid? id, CoordenadaMapaMental? free, string? port, int fallback)
    {
        var side = port is null ? fallback : Array.IndexOf(Ports, port);
        if (id is not { } nodeId) return (new(free!.X, free.Y), Normals[side]);
        var node = _nodes[nodeId];
        var tip = Shapes.Value[node.Estilo ?? "arredondado"].Ports[side] / 100;
        return (new(node.X + node.Largura * (side % 2 == 0 ? .5 : tip),
            node.Y + node.Altura * (side % 2 == 0 ? tip : .5)), Normals[side]);
    }

    private XElement DrawEdge(ConexaoMapaMental edge)
    {
        var (source, sn) = Endpoint(edge.OrigemId, edge.OrigemLivre, edge.PontoOrigem, 1);
        var (target, tn) = Endpoint(edge.DestinoId, edge.DestinoLivre, edge.PontoDestino, 3);
        var guide = edge.PontoTrajeto is { } p ? new Point(p.X, p.Y) : (Point?)null;
        var center = (source + target) * .5;
        var route = edge.Trajeto ?? "curvo";
        var label = center;
        Point[] geometry;
        string path;
        if (route == "reto")
        {
            geometry = [source, target];
            path = $"M{source}L{target}";
        }
        else if (route == "curvo" && guide is { } q)
        {
            label = q;
            var control = q * 2 - center;
            geometry = [source, control, target];
            path = $"M{source}Q{control} {target}";
        }
        else if (route == "curvo")
        {
            static double Bend(double d) => d >= 0 ? d * .5 : 6.25 * Math.Sqrt(-d);
            static Point Control(Point source, Point target, Point normal) =>
                source + normal * Bend((target.X - source.X) * normal.X + (target.Y - source.Y) * normal.Y);
            var a = Control(source, target, sn);
            var b = Control(target, source, tn);
            geometry = [source, a, b, target];
            label = (source + target) * .125 + (a + b) * .375;
            path = $"M{source}C{a} {b} {target}";
        }
        else
        {
            var start = source + sn * 20;
            var end = target + tn * 20;
            if (guide is { } waypoint)
            {
                label = waypoint;
                geometry = [source, start, sn.X != 0 ? new(waypoint.X, start.Y) : new(start.X, waypoint.Y),
                    waypoint, tn.X != 0 ? new(waypoint.X, end.Y) : new(end.X, waypoint.Y), end, target];
            }
            else
            {
                var horizontal = sn.X != 0;
                var forward = (horizontal ? end.X - start.X : end.Y - start.Y) >= 0 ? 1 : -1;
                var along = horizontal ? sn.X : sn.Y;
                var other = horizontal ? tn.X : tn.Y;
                var middle = (start + end) * .5;
                if (along * other == -1)
                {
                    var vertical = horizontal == (along == forward);
                    geometry = vertical
                        ? [source, start, new(middle.X, start.Y), new(middle.X, end.Y), end, target]
                        : [source, start, new(start.X, middle.Y), new(end.X, middle.Y), end, target];
                    label = middle;
                }
                else
                {
                    var alongCorner = horizontal ? new Point(end.X, start.Y) : new(start.X, end.Y);
                    var acrossCorner = horizontal ? new Point(start.X, end.Y) : new(end.X, start.Y);
                    var crossDistance = horizontal ? end.Y - start.Y : end.X - start.X;
                    var acrossNormal = horizontal ? tn.Y : tn.X;
                    var invert = sn != tn && crossDistance * (acrossNormal == along ? along : -along) > 0;
                    var corner = (along == forward) != invert ? alongCorner : acrossCorner;
                    geometry = [source, start, corner, end, target];
                    label = Math.Abs(start.X - end.X) >= Math.Abs(start.Y - end.Y)
                        ? new(middle.X, corner.Y) : new(corner.X, middle.Y);
                }
            }
            path = Polyline(geometry, route == "suave" ? 12 : 0);
        }

        var branch = edge.Tipo == "ramificacao";
        var stroke = edge.Cor ?? (branch ? (Dark ? "#a1a1aa" : "#71717a") : Primary);
        var thickness = edge.Espessura ?? (branch ? 2 : 1.5);
        foreach (var point in geometry) Include(point, thickness / 2);
        var group = Tag("g", Attr("opacity", edge.Opacidade ?? 1), Tag("path", Attr("d", path), Attr("fill", "none"),
            Attr("stroke", stroke), Attr("stroke-width", thickness), Attr("stroke-linejoin", "round"),
            Dash(edge.Linha ?? (branch ? null : "tracejada"), true)));

        if (edge.SetaInicial ?? (edge.Marcador == "setaDupla")) Arrow(source, geometry.Skip(1));
        if (edge.SetaFinal ?? (edge.Marcador is "seta" or "setaDupla")) Arrow(target, geometry.Reverse().Skip(1));
        if (!string.IsNullOrWhiteSpace(edge.Rotulo))
        {
            var value = edge.Rotulo.Replace('\n', ' ').Replace('\r', ' ');
            var width = TextWidth(value, 12) + 12;
            Include(new(label.X - width / 2, label.Y - 9), 0);
            Include(new(label.X + width / 2, label.Y + 9), 0);
            group.Add(Rect(label.X - width / 2, label.Y - 9, width, 18, Surface, 3),
                Text(value, label.X, label.Y + 4, 12, Ink, "middle"));
            _smallestFont = Math.Min(_smallestFont, 12);
        }
        return group;

        void Arrow(Point tip, IEnumerable<Point> points)
        {
            var size = Math.Clamp(6 + thickness * 2, 9, 23);
            var from = points.FirstOrDefault(point => point.Distance(tip) > .001, tip);
            var length = tip.Distance(from);
            if (length == 0) return;
            var direction = (tip - from) * (1 / length);
            var back = tip - direction * size;
            var side = new Point(-direction.Y, direction.X) * (size * .44);
            var a = back + side;
            var b = back - side;
            Include(a, 0);
            Include(b, 0);
            group.Add(Tag("path", Attr("d", $"M{tip}L{a} {b}Z"), Attr("fill", stroke)));
        }
    }

    private static string Polyline(Point[] points, double radius)
    {
        points = points.Where((point, i) => i == 0 || points[i - 1].Distance(point) > .001).ToArray();
        var path = new StringBuilder($"M{points[0]}");
        for (var i = 1; i < points.Length - 1; i++)
        {
            var p = points[i];
            var before = points[i - 1];
            var after = points[i + 1];
            var size = Math.Min(radius, Math.Min(p.Distance(before), p.Distance(after)) / 2);
            if (size == 0 || before.X == after.X || before.Y == after.Y) path.Append($"L{p}");
            else path.Append($"L{p + (before - p) * (size / p.Distance(before))}Q{p} {p + (after - p) * (size / p.Distance(after))}");
        }
        return path.Append($"L{points[^1]}").ToString();
    }
}
