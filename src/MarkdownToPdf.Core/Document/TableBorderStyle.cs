namespace MarkdownToPdf.Core.Document;

/// <summary>
/// Which borders are drawn around and between table cells.
/// </summary>
public enum TableBorderStyle
{
    /// <summary>No borders.</summary>
    None = 0,

    /// <summary>Full grid (outer and inner horizontal and vertical lines).</summary>
    Grid = 1,

    /// <summary>Horizontal lines only.</summary>
    Horizontal = 2,

    /// <summary>Vertical lines only.</summary>
    Vertical = 3
}
