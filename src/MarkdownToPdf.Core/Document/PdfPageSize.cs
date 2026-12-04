namespace MarkdownToPdf.Core.Document;

/// <summary>
/// Page dimensions in PDF points.
/// </summary>
public readonly struct PdfPageSize
{
    /// <summary>Page width in PDF points.</summary>
    public double Width { get; }

    /// <summary>Page height in PDF points.</summary>
    public double Height { get; }

    /// <summary>
    /// Creates a page size.
    /// </summary>
    /// <param name="width">Positive width in PDF points.</param>
    /// <param name="height">Positive height in PDF points.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public PdfPageSize(double width, double height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Width = width;
        Height = height;
    }

    /// <summary>ISO A4 page size (595 × 842 points).</summary>
    public static PdfPageSize A4 => new(595, 842);
}
