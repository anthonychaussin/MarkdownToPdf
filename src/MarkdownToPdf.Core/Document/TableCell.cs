namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A single cell within a <see cref="TableRow"/>.
/// </summary>
public sealed class TableCell
{
    /// <summary>Inline runs that form the cell text.</summary>
    public IReadOnlyList<InlineRun> Inlines { get; }

    /// <summary>
    /// Optional per-cell vertical alignment override.
    /// When <see langword="null"/>, the table's default is used.
    /// </summary>
    public TableCellVerticalAlignment? VerticalAlignment { get; }

    /// <summary>
    /// Creates a table cell.
    /// </summary>
    /// <param name="inlines">Non-empty list of inline runs.</param>
    /// <param name="verticalAlignment">Optional vertical alignment override.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inlines"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="inlines"/> is empty.</exception>
    public TableCell(IReadOnlyList<InlineRun> inlines, TableCellVerticalAlignment? verticalAlignment = null)
    {
        ArgumentNullException.ThrowIfNull(inlines);
        if (inlines.Count == 0)
        {
            throw new ArgumentException("Table cell must contain at least one inline run.", nameof(inlines));
        }

        Inlines = [.. inlines];
        VerticalAlignment = verticalAlignment;
    }
}
