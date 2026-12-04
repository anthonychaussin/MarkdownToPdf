namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A row of cells within a <see cref="Table"/>.
/// </summary>
public sealed class TableRow
{
    /// <summary>Cells in column order.</summary>
    public IReadOnlyList<TableCell> Cells { get; }

    /// <summary>Whether this row is treated as a header row.</summary>
    public bool IsHeader { get; }

    /// <summary>
    /// Creates a table row.
    /// </summary>
    /// <param name="cells">Non-empty list of cells.</param>
    /// <param name="isHeader"><see langword="true"/> if this is a header row.</param>
    /// <exception cref="ArgumentNullException"><paramref name="cells"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="cells"/> is empty.</exception>
    public TableRow(IReadOnlyList<TableCell> cells, bool isHeader = false)
    {
        ArgumentNullException.ThrowIfNull(cells);
        if (cells.Count == 0)
        {
            throw new ArgumentException("Table row must contain at least one cell.", nameof(cells));
        }

        Cells = [.. cells];
        IsHeader = isHeader;
    }
}
