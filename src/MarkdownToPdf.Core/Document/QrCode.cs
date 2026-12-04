namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A QR code element rendered from textual <see cref="Content"/>.
/// </summary>
public sealed class QrCode : IDocumentElement
{
    /// <summary>Default side length in PDF points.</summary>
    public const double DefaultSize = 96;

    /// <summary>Payload encoded into the QR code.</summary>
    public string Content { get; }

    /// <summary>Side length of the square QR code in PDF points.</summary>
    public double Size { get; }

    /// <summary>Error-correction level used when generating the matrix.</summary>
    public QrErrorCorrectionLevel ErrorCorrection { get; }

    /// <summary>
    /// Creates a QR code element.
    /// </summary>
    /// <param name="content">Non-empty payload to encode.</param>
    /// <param name="size">Positive side length in PDF points.</param>
    /// <param name="errorCorrection">Error-correction level (defaults to <see cref="QrErrorCorrectionLevel.M"/>).</param>
    /// <exception cref="ArgumentException"><paramref name="content"/> is null or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size"/> is not positive.</exception>
    public QrCode(
        string content,
        double size = DefaultSize,
        QrErrorCorrectionLevel errorCorrection = QrErrorCorrectionLevel.M)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("QR code content must be non-empty.", nameof(content));
        }

        if (size <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "QR code size must be positive.");
        }

        Content = content;
        Size = size;
        ErrorCorrection = errorCorrection;
    }
}
