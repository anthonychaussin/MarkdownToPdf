namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A single item within a <see cref="BulletList"/>.
/// </summary>
public sealed class ListItem
{
    /// <summary>Inline runs that form the item text.</summary>
    public IReadOnlyList<InlineRun> Inlines { get; }

    /// <summary>
    /// Creates a list item.
    /// </summary>
    /// <param name="inlines">Non-empty list of inline runs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inlines"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="inlines"/> is empty.</exception>
    public ListItem(IReadOnlyList<InlineRun> inlines)
    {
        ArgumentNullException.ThrowIfNull(inlines);
        if (inlines.Count == 0)
        {
            throw new ArgumentException("List item must contain at least one inline run.", nameof(inlines));
        }

        Inlines = [.. inlines];
    }

    /// <summary>
    /// Creates a list item from a single styled text run.
    /// </summary>
    /// <param name="text">Non-empty item text.</param>
    /// <param name="style">Text style applied to <paramref name="text"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="text"/> is null or whitespace.</exception>
    public static ListItem FromText(string text, TextStyle style = TextStyle.Regular)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("List item text must be non-empty.", nameof(text));
        }

        return new ListItem([new InlineRun(text, style)]);
    }
}
