namespace MarkdownToPdf.Fonts;

/// <summary>
/// A PDF font resource: either a built-in standard font or an embedded TrueType face.
/// </summary>
public sealed class PdfFont
{
    /// <summary>PostScript / PDF font name.</summary>
    public string Name { get; }

    /// <summary>Whether this is a standard or TrueType font.</summary>
    public PdfFontKind Kind { get; }

    /// <summary>Parsed TrueType metrics when <see cref="Kind"/> is <see cref="PdfFontKind.TrueType"/>; otherwise <see langword="null"/>.</summary>
    public TrueTypeFontData? TrueTypeData { get; }

    private PdfFont(string name, PdfFontKind kind, TrueTypeFontData? trueTypeData)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Kind = kind;
        TrueTypeData = trueTypeData;
    }

    /// <summary>
    /// Creates a PDF standard (Type 1) font.
    /// </summary>
    /// <param name="font">Standard font face to use.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="font"/> is not a known value.</exception>
    public static PdfFont Standard(PdfStandardFont font)
    {
        var name = font switch
        {
            PdfStandardFont.Helvetica => "Helvetica",
            PdfStandardFont.HelveticaBold => "Helvetica-Bold",
            PdfStandardFont.HelveticaOblique => "Helvetica-Oblique",
            PdfStandardFont.Courier => "Courier",
            _ => throw new ArgumentOutOfRangeException(nameof(font), "Unknown standard font.")
        };

        return new PdfFont(name, PdfFontKind.Standard, null);
    }

    /// <summary>
    /// Loads and parses a TrueType font from disk.
    /// </summary>
    /// <param name="path">Non-empty path to a <c>.ttf</c> file.</param>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null or whitespace.</exception>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="IOException">The file could not be read.</exception>
    /// <exception cref="InvalidDataException">The file is not a valid TrueType font.</exception>
    public static PdfFont FromTrueTypeFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Font path must be non-empty.", nameof(path));
        }

        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Font file not found.", path);
        }

        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new IOException($"Unable to read TrueType font file '{path}'.", ex);
        }

        TrueTypeFontData data;
        try
        {
            data = TrueTypeFontParser.Parse(bytes);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new InvalidDataException($"Invalid or unsupported TrueType font file '{path}'.", ex);
        }

        return new PdfFont(data.PostScriptName, PdfFontKind.TrueType, data);
    }
}
