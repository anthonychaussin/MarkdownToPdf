namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A heading block with a level from 1 to 6.
/// </summary>
public sealed class Heading : IDocumentElement
{
    /// <summary>Heading level (1–6).</summary>
    public int Level { get; }

    /// <summary>Inline runs that form the heading text.</summary>
    public IReadOnlyList<InlineRun> Inlines { get; }

    /// <summary>
    /// Creates a heading.
    /// </summary>
    /// <param name="level">Level from 1 to 6 inclusive.</param>
    /// <param name="inlines">Non-empty list of inline runs.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="level"/> is outside 1–6.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="inlines"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="inlines"/> is empty.</exception>
    public Heading(int level, IReadOnlyList<InlineRun> inlines)
    {
        if (level < 1 || level > 6)
        {
            throw new ArgumentOutOfRangeException(nameof(level), "Heading level must be between 1 and 6.");
        }

        ArgumentNullException.ThrowIfNull(inlines);
        if (inlines.Count == 0)
        {
            throw new ArgumentException("Heading must contain at least one inline run.", nameof(inlines));
        }

        Inlines = [.. inlines];
        Level = level;
    }

    /// <summary>
    /// Creates a heading from a single styled text run.
    /// </summary>
    /// <param name="level">Level from 1 to 6 inclusive.</param>
    /// <param name="text">Non-empty heading text.</param>
    /// <param name="style">Text style applied to <paramref name="text"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="text"/> is null or whitespace.</exception>
    public static Heading FromText(int level, string text, TextStyle style = TextStyle.Regular)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Heading text must be non-empty.", nameof(text));
        }

        return new Heading(level, [new InlineRun(text, style)]);
    }
}
