namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A paragraph of inline runs with optional horizontal alignment.
/// </summary>
public sealed class Paragraph : IDocumentElement
{
    /// <summary>Inline runs that form the paragraph text.</summary>
    public IReadOnlyList<InlineRun> Inlines { get; }

    /// <summary>Horizontal alignment of the paragraph.</summary>
    public ParagraphAlignment Alignment { get; }

    /// <summary>
    /// Creates a paragraph.
    /// </summary>
    /// <param name="inlines">Non-empty list of inline runs.</param>
    /// <param name="alignment">Horizontal alignment (defaults to left).</param>
    /// <exception cref="ArgumentNullException"><paramref name="inlines"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="inlines"/> is empty.</exception>
    public Paragraph(IReadOnlyList<InlineRun> inlines, ParagraphAlignment alignment = ParagraphAlignment.Left)
    {
        ArgumentNullException.ThrowIfNull(inlines);
        if (inlines.Count == 0)
        {
            throw new ArgumentException("Paragraph must contain at least one inline run.", nameof(inlines));
        }

        Inlines = [.. inlines];
        Alignment = alignment;
    }

    /// <summary>
    /// Creates a paragraph from a single styled text run.
    /// </summary>
    /// <param name="text">Non-empty paragraph text.</param>
    /// <param name="style">Text style applied to <paramref name="text"/>.</param>
    /// <param name="alignment">Horizontal alignment (defaults to left).</param>
    /// <exception cref="ArgumentException"><paramref name="text"/> is null or whitespace.</exception>
    public static Paragraph FromText(
        string text,
        TextStyle style = TextStyle.Regular,
        ParagraphAlignment alignment = ParagraphAlignment.Left)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Paragraph text must be non-empty.", nameof(text));
        }

        return new Paragraph([new InlineRun(text, style)], alignment);
    }
}
