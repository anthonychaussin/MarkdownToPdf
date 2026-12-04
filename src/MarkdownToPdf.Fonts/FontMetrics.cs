namespace MarkdownToPdf.Fonts;

/// <summary>
/// Measures text runs against <see cref="PdfFont"/> faces for layout.
/// </summary>
/// <remarks>
/// Standard PDF fonts are limited to ASCII. Embedded TrueType faces support
/// Unicode BMP code points present in the font cmap.
/// </remarks>
public static class FontMetrics
{
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<PdfFont, int[]> AsciiWidthCache = new();

    /// <summary>
    /// Returns the advance width of <paramref name="text"/> at <paramref name="fontSize"/> in PDF points.
    /// </summary>
    public static double MeasureText(PdfFont font, double fontSize, string text)
    {
        ArgumentNullException.ThrowIfNull(font);
        ArgumentNullException.ThrowIfNull(text);

        if (fontSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(fontSize), "Font size must be positive.");
        }

        if (text.Length == 0)
        {
            return 0;
        }

        if (font.Kind == PdfFontKind.TrueType && font.TrueTypeData is not null)
        {
            return MeasureTrueType(font.TrueTypeData, fontSize, text);
        }

        var widths = AsciiWidthCache.GetOrAdd(font, static f => BuildAsciiWidths(f));
        var totalUnits = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (ch > 127)
            {
                throw new NotSupportedException(
                    "Standard PDF fonts only support ASCII. Embed a TrueType font for Unicode text.");
            }

            var width = widths[ch];
            if (width < 0)
            {
                throw new NotSupportedException(
                    $"Font '{font.Name}' does not support character '{ch}' (U+{(int)ch:X4}).");
            }

            totalUnits += width;
        }

        return totalUnits * fontSize / 1000.0;
    }

    private static double MeasureTrueType(TrueTypeFontData data, double fontSize, string text)
    {
        var totalUnits = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (char.IsHighSurrogate(ch))
            {
                throw new NotSupportedException(
                    "Characters outside the Unicode BMP are not supported by the embedded TrueType cmap.");
            }

            if (char.IsLowSurrogate(ch))
            {
                throw new NotSupportedException($"Unexpected low surrogate U+{(int)ch:X4} in text.");
            }

            var codePoint = (int)ch;
            if (!data.Widths.TryGetValue(codePoint, out var width))
            {
                throw new NotSupportedException(
                    $"Font '{data.PostScriptName}' does not support character '{ch}' (U+{codePoint:X4}).");
            }

            totalUnits += width;
        }

        return totalUnits * fontSize / 1000.0;
    }

    private static int[] BuildAsciiWidths(PdfFont font)
    {
        if (font.Kind == PdfFontKind.TrueType && font.TrueTypeData is not null)
        {
            var widths = new int[128];
            Array.Fill(widths, -1);
            for (var code = 0; code < widths.Length; code++)
            {
                if (font.TrueTypeData.Widths.TryGetValue(code, out var width))
                {
                    widths[code] = width;
                }
            }

            return widths;
        }

        var standardWidths = new int[128];
        for (var code = 0; code < standardWidths.Length; code++)
        {
            standardWidths[code] = code == ' ' ? 250 : 600;
        }

        return standardWidths;
    }
}
