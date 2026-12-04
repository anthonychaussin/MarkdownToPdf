namespace MarkdownToPdf.Fonts;

/// <summary>
/// Distinguishes built-in PDF standard fonts from embedded TrueType faces.
/// </summary>
public enum PdfFontKind
{
    /// <summary>One of the 14 PDF standard Type 1 fonts.</summary>
    Standard = 0,

    /// <summary>An embedded TrueType font.</summary>
    TrueType = 1
}
