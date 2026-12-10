using System.Drawing;
using System.Globalization;

namespace RapidWiki.Infrastructure.Services.ProcedurePdf;

internal static class ProcedurePdfColor
{
    public static string? Parse(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        value = value.ToLowerInvariant();
        if (value[0] == '#')
        {
            var hex = value[1..];
            if (hex.Length is 3 or 4)
                hex = string.Concat(hex.Select(digit => new string(digit, 2)));
            // CSS places alpha last. QuestPDF expects it first.
            return hex.Length == 8 ? $"#{hex[6..]}{hex[..6]}" : $"#{hex}";
        }

        if (value.StartsWith("var(", StringComparison.Ordinal))
            return value switch
            {
                "var(--tt-bg-color)" => "#ffffff",
                "var(--tt-color-highlight-gray)" => "#ebedf0",
                "var(--tt-color-highlight-brown)" => "#eddeda",
                "var(--tt-color-highlight-orange)" => "#fed7aa",
                "var(--tt-color-highlight-yellow)" => "#fef08a",
                "var(--tt-color-highlight-green)" => "#bbf7d0",
                "var(--tt-color-highlight-blue)" => "#bfdbfe",
                "var(--tt-color-highlight-purple)" => "#e9d5ff",
                "var(--tt-color-highlight-pink)" => "#fce7f3",
                "var(--tt-color-highlight-red)" => "#fecaca",
                _ => null,
            };

        var open = value.IndexOf('(');
        if (open < 0)
        {
            var named = Color.FromName(value);
            return named.IsKnownColor && !named.IsSystemColor
                ? $"#{named.A:X2}{named.R:X2}{named.G:X2}{named.B:X2}" : null;
        }

        var parts = value[(open + 1)..^1].Split([',', ' ', '/'], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is < 3 or > 4 ||
            !TryNumber(parts[0], 255, out var first) ||
            !TryNumber(parts[1], 255, out var second) ||
            !TryNumber(parts[2], 255, out var third))
            return null;

        var alpha = 1d;
        if (parts.Length == 4 && !TryNumber(parts[3], 1, out alpha))
            return null;

        return value.StartsWith("hsl", StringComparison.Ordinal)
            ? FromHsl(first, second / 255, third / 255, alpha)
            : Hex(first, second, third, alpha);
    }

    private static bool TryNumber(string input, double percentageScale, out double number)
    {
        var percentage = input.EndsWith('%');
        if (!double.TryParse(percentage ? input[..^1] : input, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
            return false;

        if (percentage)
            number *= percentageScale / 100;
        return double.IsFinite(number);
    }

    private static string FromHsl(double hue, double saturation, double lightness, double alpha)
    {
        hue = ((hue % 360) + 360) % 360 / 30;
        saturation = Math.Clamp(saturation, 0, 1);
        lightness = Math.Clamp(lightness, 0, 1);
        var amplitude = saturation * Math.Min(lightness, 1 - lightness);
        double Channel(double offset)
        {
            var k = (offset + hue) % 12;
            return 255 * (lightness - amplitude * Math.Clamp(Math.Min(k - 3, 9 - k), -1, 1));
        }

        return Hex(Channel(0), Channel(8), Channel(4), alpha);
    }

    private static string Hex(double red, double green, double blue, double alpha)
    {
        static int Channel(double value) => (int)Math.Round(Math.Clamp(value, 0, 255));
        return $"#{Channel(alpha * 255):X2}{Channel(red):X2}{Channel(green):X2}{Channel(blue):X2}";
    }
}
