namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A tabular block of rows with optional borders, padding, and column alignments.
/// </summary>
public sealed class Table : IDocumentElement
{
    /// <summary>Rows in document order.</summary>
    public IReadOnlyList<TableRow> Rows { get; }

    /// <summary>Which borders are drawn.</summary>
    public TableBorderStyle BorderStyle { get; }

    /// <summary>Border stroke thickness in PDF points.</summary>
    public double BorderThickness { get; }

    /// <summary>Padding inside each cell in PDF points.</summary>
    public double CellPadding { get; }

    /// <summary>Per-column horizontal alignments (may be shorter than the column count).</summary>
    public IReadOnlyList<TableColumnAlignment> ColumnAlignments { get; }

    /// <summary>Default vertical alignment for cells that do not override it.</summary>
    public TableCellVerticalAlignment DefaultCellVerticalAlignment { get; }

    /// <summary>
    /// Creates a table.
    /// </summary>
    /// <param name="rows">Non-empty list of rows.</param>
    /// <param name="borderStyle">Border style (defaults to none).</param>
    /// <param name="borderThickness">Positive border thickness in PDF points.</param>
    /// <param name="columnAlignments">Optional per-column alignments.</param>
    /// <param name="cellPadding">Non-negative cell padding in PDF points.</param>
    /// <param name="defaultCellVerticalAlignment">Default cell vertical alignment.</param>
    /// <exception cref="ArgumentNullException"><paramref name="rows"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="rows"/> is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="borderThickness"/> is not positive, or <paramref name="cellPadding"/> is negative.</exception>
    public Table(
        IReadOnlyList<TableRow> rows,
        TableBorderStyle borderStyle = TableBorderStyle.None,
        double borderThickness = 0.5,
        IReadOnlyList<TableColumnAlignment>? columnAlignments = null,
        double cellPadding = 8.0,
        TableCellVerticalAlignment defaultCellVerticalAlignment = TableCellVerticalAlignment.Top)
    {
        ArgumentNullException.ThrowIfNull(rows);
        if (rows.Count == 0)
        {
            throw new ArgumentException("Table must contain at least one row.", nameof(rows));
        }

        Rows = [.. rows];
        BorderStyle = borderStyle;
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(borderThickness);
        BorderThickness = borderThickness;
        ArgumentOutOfRangeException.ThrowIfNegative(cellPadding);
        CellPadding = cellPadding;
        ColumnAlignments = columnAlignments is null ? [] : [.. columnAlignments];
        DefaultCellVerticalAlignment = defaultCellVerticalAlignment;
    }
}
