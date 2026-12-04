namespace MarkdownToPdf.Core.Document;

/// <summary>
/// An unordered (bullet) list of items.
/// </summary>
public sealed class BulletList : IDocumentElement
{
    /// <summary>Items in document order.</summary>
    public IReadOnlyList<ListItem> Items { get; }

    /// <summary>
    /// Creates a bullet list.
    /// </summary>
    /// <param name="items">Non-empty list of items.</param>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="items"/> is empty.</exception>
    public BulletList(IReadOnlyList<ListItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            throw new ArgumentException("Bullet list must contain at least one item.", nameof(items));
        }

        Items = [.. items];
    }
}
