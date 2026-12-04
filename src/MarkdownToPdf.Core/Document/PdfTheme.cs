using MarkdownToPdf.Fonts;

namespace MarkdownToPdf.Core.Document;

/// <summary>
/// Visual theme applied when laying out and rendering a <see cref="PdfDocument"/>:
/// fonts, page size, margins, and typographic sizes.
/// </summary>
public sealed class PdfTheme(
    PdfFont regularFont,
    PdfFont boldFont,
    PdfFont italicFont,
    PdfFont monospaceFont,
    PdfPageSize pageSize,
    Margins pageMargins,
    double bodyFontSize = 12,
    double heading1Size = 24,
    double heading2Size = 18,
    double heading3Size = 14,
    double heading4Size = 13,
    double blockSpacing = 8)
{
    /// <summary>Page size used for layout.</summary>
    public PdfPageSize PageSize { get; } = pageSize;

    /// <summary>Page margins used for layout.</summary>
    public Margins PageMargins { get; } = pageMargins;

    /// <summary>Font used for regular body text.</summary>
    public PdfFont RegularFont { get; } = regularFont ?? throw new ArgumentNullException(nameof(regularFont));

    /// <summary>Font used for bold text.</summary>
    public PdfFont BoldFont { get; } = boldFont ?? throw new ArgumentNullException(nameof(boldFont));

    /// <summary>Font used for italic text.</summary>
    public PdfFont ItalicFont { get; } = italicFont ?? throw new ArgumentNullException(nameof(italicFont));

    /// <summary>Font used for monospace text.</summary>
    public PdfFont MonospaceFont { get; } = monospaceFont ?? throw new ArgumentNullException(nameof(monospaceFont));

    /// <summary>Body text size in PDF points.</summary>
    public double BodyFontSize { get; } = RequirePositive(bodyFontSize, nameof(bodyFontSize));

    /// <summary>Heading level 1 size in PDF points.</summary>
    public double Heading1Size { get; } = RequirePositive(heading1Size, nameof(heading1Size));

    /// <summary>Heading level 2 size in PDF points.</summary>
    public double Heading2Size { get; } = RequirePositive(heading2Size, nameof(heading2Size));

    /// <summary>Heading level 3 size in PDF points.</summary>
    public double Heading3Size { get; } = RequirePositive(heading3Size, nameof(heading3Size));

    /// <summary>Heading level 4 (and deeper) size in PDF points.</summary>
    public double Heading4Size { get; } = RequirePositive(heading4Size, nameof(heading4Size));

    /// <summary>Vertical spacing inserted between block elements, in PDF points.</summary>
    public double BlockSpacing { get; } = RequireNonNegative(blockSpacing, nameof(blockSpacing));

    /// <summary>
    /// Creates the built-in default theme (Helvetica/Courier on A4 with 1-inch margins).
    /// </summary>
    public static PdfTheme Default()
    {
        return new PdfTheme(
            PdfFont.Standard(PdfStandardFont.Helvetica),
            PdfFont.Standard(PdfStandardFont.HelveticaBold),
            PdfFont.Standard(PdfStandardFont.HelveticaOblique),
            PdfFont.Standard(PdfStandardFont.Courier),
            PdfPageSize.A4,
            Margins.Uniform(72));
    }

    /// <summary>
    /// Creates a theme that uses the same TrueType file for every style.
    /// </summary>
    /// <param name="fontPath">Path to a TrueType font file.</param>
    /// <param name="pageSize">Optional page size (defaults to A4).</param>
    /// <param name="pageMargins">Optional margins (defaults to 72 pt).</param>
    /// <param name="bodyFontSize">Body text size in PDF points.</param>
    /// <param name="heading1Size">Heading 1 size in PDF points.</param>
    /// <param name="heading2Size">Heading 2 size in PDF points.</param>
    /// <param name="heading3Size">Heading 3 size in PDF points.</param>
    /// <param name="heading4Size">Heading 4 size in PDF points.</param>
    /// <param name="blockSpacing">Block spacing in PDF points.</param>
    public static PdfTheme FromTrueTypeFile(
        string fontPath,
        PdfPageSize? pageSize = null,
        Margins? pageMargins = null,
        double bodyFontSize = 12,
        double heading1Size = 24,
        double heading2Size = 18,
        double heading3Size = 14,
        double heading4Size = 13,
        double blockSpacing = 8)
    {
        var font = PdfFont.FromTrueTypeFile(fontPath);
        return new PdfTheme(
            font,
            font,
            font,
            font,
            pageSize ?? PdfPageSize.A4,
            pageMargins ?? Margins.Uniform(72),
            bodyFontSize,
            heading1Size,
            heading2Size,
            heading3Size,
            heading4Size,
            blockSpacing);
    }

    /// <summary>
    /// Creates a theme from distinct TrueType files for each style.
    /// </summary>
    /// <param name="regularPath">Path to the regular TrueType font.</param>
    /// <param name="boldPath">Path to the bold TrueType font.</param>
    /// <param name="italicPath">Path to the italic TrueType font.</param>
    /// <param name="monospacePath">Path to the monospace TrueType font.</param>
    /// <param name="pageSize">Optional page size (defaults to A4).</param>
    /// <param name="pageMargins">Optional margins (defaults to 72 pt).</param>
    /// <param name="bodyFontSize">Body text size in PDF points.</param>
    /// <param name="heading1Size">Heading 1 size in PDF points.</param>
    /// <param name="heading2Size">Heading 2 size in PDF points.</param>
    /// <param name="heading3Size">Heading 3 size in PDF points.</param>
    /// <param name="heading4Size">Heading 4 size in PDF points.</param>
    /// <param name="blockSpacing">Block spacing in PDF points.</param>
    public static PdfTheme FromTrueTypeFiles(
        string regularPath,
        string boldPath,
        string italicPath,
        string monospacePath,
        PdfPageSize? pageSize = null,
        Margins? pageMargins = null,
        double bodyFontSize = 12,
        double heading1Size = 24,
        double heading2Size = 18,
        double heading3Size = 14,
        double heading4Size = 13,
        double blockSpacing = 8)
    {
        return new PdfTheme(
            PdfFont.FromTrueTypeFile(regularPath),
            PdfFont.FromTrueTypeFile(boldPath),
            PdfFont.FromTrueTypeFile(italicPath),
            PdfFont.FromTrueTypeFile(monospacePath),
            pageSize ?? PdfPageSize.A4,
            pageMargins ?? Margins.Uniform(72),
            bodyFontSize,
            heading1Size,
            heading2Size,
            heading3Size,
            heading4Size,
            blockSpacing);
    }

    private static double RequirePositive(double value, string name)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(name, "Value must be positive.");
        }

        return value;
    }

    private static double RequireNonNegative(double value, string name)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(name, "Value must be non-negative.");
        }

        return value;
    }
}
