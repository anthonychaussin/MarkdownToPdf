namespace MarkdownToPdf.Core.Document;

/// <summary>
/// Supported 1-D barcode symbologies.
/// </summary>
public enum BarcodeKind
{
    /// <summary>Code 128 symbology.</summary>
    Code128
}

/// <summary>
/// A 1-D barcode element rendered from textual <see cref="Content"/>.
/// </summary>
public sealed class Barcode : IDocumentElement
{
    /// <summary>Default rendered width in PDF points.</summary>
    public const double DefaultWidth = 180;

    /// <summary>Default rendered height in PDF points.</summary>
    public const double DefaultHeight = 60;

    /// <summary>Payload encoded into the barcode.</summary>
    public string Content { get; }

    /// <summary>Barcode symbology.</summary>
    public BarcodeKind Kind { get; }

    /// <summary>Rendered width in PDF points.</summary>
    public double Width { get; }

    /// <summary>Rendered height in PDF points.</summary>
    public double Height { get; }

    /// <summary>
    /// Creates a barcode element.
    /// </summary>
    /// <param name="content">Non-empty payload to encode.</param>
    /// <param name="kind">Symbology (defaults to Code 128).</param>
    /// <param name="width">Positive width in PDF points.</param>
    /// <param name="height">Positive height in PDF points.</param>
    /// <exception cref="ArgumentException"><paramref name="content"/> is null or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public Barcode(
        string content,
        BarcodeKind kind = BarcodeKind.Code128,
        double width = DefaultWidth,
        double height = DefaultHeight)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Barcode content must be non-empty.", nameof(content));
        }

        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Barcode width must be positive.");
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Barcode height must be positive.");
        }

        Content = content;
        Kind = kind;
        Width = width;
        Height = height;
    }
}
