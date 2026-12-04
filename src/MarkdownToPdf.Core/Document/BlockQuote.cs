namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A block quotation containing one or more inline runs.
/// </summary>
public sealed class BlockQuote : IDocumentElement
{
    /// <summary>Inline runs that form the quoted text.</summary>
    public IReadOnlyList<InlineRun> Inlines { get; }

    /// <summary>
    /// Creates a block quote.
    /// </summary>
    /// <param name="inlines">Non-empty list of inline runs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inlines"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="inlines"/> is empty.</exception>
    public BlockQuote(IReadOnlyList<InlineRun> inlines)
    {
        ArgumentNullException.ThrowIfNull(inlines);
        if (inlines.Count == 0)
        {
            throw new ArgumentException("Block quote must contain at least one inline run.", nameof(inlines));
        }

        Inlines = [.. inlines];
    }
}
