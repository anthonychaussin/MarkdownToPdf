namespace MarkdownToPdf.Fonts;

/// <summary>
/// Parsed TrueType metrics and font-file bytes used when embedding a face in a PDF.
/// </summary>
public sealed class TrueTypeFontData(
    string postScriptName,
    int unitsPerEm,
    short ascent,
    short descent,
    short xMin,
    short yMin,
    short xMax,
    short yMax,
    double italicAngle,
    IReadOnlyDictionary<int, int> widths,
    IReadOnlyDictionary<int, int> glyphIds,
    IReadOnlyDictionary<int, int> glyphWidths,
    byte[] fontFile)
{
    /// <summary>PostScript name written into the PDF font dictionary.</summary>
    public string PostScriptName { get; } = postScriptName ?? throw new ArgumentNullException(nameof(postScriptName));

    /// <summary>Font design units per em.</summary>
    public int UnitsPerEm { get; } = unitsPerEm;

    /// <summary>Typographic ascent in font units.</summary>
    public short Ascent { get; } = ascent;

    /// <summary>Typographic descent in font units.</summary>
    public short Descent { get; } = descent;

    /// <summary>Glyph bounding-box minimum X.</summary>
    public short XMin { get; } = xMin;

    /// <summary>Glyph bounding-box minimum Y.</summary>
    public short YMin { get; } = yMin;

    /// <summary>Glyph bounding-box maximum X.</summary>
    public short XMax { get; } = xMax;

    /// <summary>Glyph bounding-box maximum Y.</summary>
    public short YMax { get; } = yMax;

    /// <summary>Italic angle in degrees.</summary>
    public double ItalicAngle { get; } = italicAngle;

    /// <summary>Advance widths keyed by Unicode code point, in thousandths of an em.</summary>
    public IReadOnlyDictionary<int, int> Widths { get; } = widths ?? throw new ArgumentNullException(nameof(widths));

    /// <summary>Glyph indices keyed by Unicode code point (BMP via cmap format 4).</summary>
    public IReadOnlyDictionary<int, int> GlyphIds { get; } = glyphIds ?? throw new ArgumentNullException(nameof(glyphIds));

    /// <summary>Advance widths keyed by glyph index, in thousandths of an em.</summary>
    public IReadOnlyDictionary<int, int> GlyphWidths { get; } = glyphWidths ?? throw new ArgumentNullException(nameof(glyphWidths));

    /// <summary>Raw TrueType font file bytes to embed.</summary>
    public byte[] FontFile { get; } = fontFile ?? throw new ArgumentNullException(nameof(fontFile));
}
