using StbImageSharp;

namespace MarkdownToPdf.Core.Document;

/// <summary>
/// An embedded RGB image element with optional display size in PDF points.
/// </summary>
public sealed class PdfImage : IDocumentElement
{
    /// <summary>Source pixel width.</summary>
    public int PixelWidth { get; }

    /// <summary>Source pixel height.</summary>
    public int PixelHeight { get; }

    /// <summary>Raw RGB24 pixel buffer (<c>width × height × 3</c> bytes).</summary>
    public byte[] RgbData { get; }

    /// <summary>Display width in PDF points.</summary>
    public double Width { get; }

    /// <summary>Display height in PDF points.</summary>
    public double Height { get; }

    /// <summary>
    /// Creates an image from a raw RGB24 buffer.
    /// </summary>
    /// <param name="pixelWidth">Positive source width in pixels.</param>
    /// <param name="pixelHeight">Positive source height in pixels.</param>
    /// <param name="rgbData">RGB24 buffer whose length must equal <c>pixelWidth × pixelHeight × 3</c>.</param>
    /// <param name="width">Optional display width in PDF points; aspect ratio is preserved when only one dimension is set.</param>
    /// <param name="height">Optional display height in PDF points.</param>
    /// <exception cref="ArgumentOutOfRangeException">A dimension is not positive.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="rgbData"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="rgbData"/> length does not match the pixel dimensions.</exception>
    public PdfImage(
        int pixelWidth,
        int pixelHeight,
        byte[] rgbData,
        double? width = null,
        double? height = null)
    {
        if (pixelWidth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pixelWidth), "Image pixel width must be positive.");
        }

        if (pixelHeight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pixelHeight), "Image pixel height must be positive.");
        }

        ArgumentNullException.ThrowIfNull(rgbData);

        var expectedLength = checked(pixelWidth * pixelHeight * 3);
        if (rgbData.Length != expectedLength)
        {
            throw new ArgumentException(
                $"RGB data length must equal pixelWidth * pixelHeight * 3 ({expectedLength}).",
                nameof(rgbData));
        }

        var (resolvedWidth, resolvedHeight) = ResolveDimensions(pixelWidth, pixelHeight, width, height);

        PixelWidth = pixelWidth;
        PixelHeight = pixelHeight;
        RgbData = [.. rgbData];
        Width = resolvedWidth;
        Height = resolvedHeight;
    }

    /// <summary>
    /// Loads an image from a file path and optionally sets its display size.
    /// </summary>
    /// <param name="path">Non-empty path to an encoded image file.</param>
    /// <param name="width">Optional display width in PDF points.</param>
    /// <param name="height">Optional display height in PDF points.</param>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null or whitespace.</exception>
    public static PdfImage FromFile(string path, double? width = null, double? height = null)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Image path must be non-empty.", nameof(path));
        }

        var encoded = File.ReadAllBytes(path);
        return FromBytes(encoded, width, height);
    }

    /// <summary>
    /// Loads an image from encoded bytes (PNG, JPEG, BMP, TGA, … via StbImageSharp)
    /// and optionally sets its display size.
    /// </summary>
    /// <param name="encodedBytes">Non-empty encoded image payload.</param>
    /// <param name="width">Optional display width in PDF points.</param>
    /// <param name="height">Optional display height in PDF points.</param>
    /// <exception cref="ArgumentNullException"><paramref name="encodedBytes"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="encodedBytes"/> is empty.</exception>
    public static PdfImage FromBytes(byte[] encodedBytes, double? width = null, double? height = null)
    {
        ArgumentNullException.ThrowIfNull(encodedBytes);
        if (encodedBytes.Length == 0)
        {
            throw new ArgumentException("Encoded image bytes must be non-empty.", nameof(encodedBytes));
        }

        ImageResult image;
        try
        {
            image = ImageResult.FromMemory(encodedBytes, ColorComponents.RedGreenBlue);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new InvalidDataException("Unable to decode image bytes.", ex);
        }

        return new PdfImage(image.Width, image.Height, image.Data, width, height);
    }

    private static (double Width, double Height) ResolveDimensions(
        int pixelWidth,
        int pixelHeight,
        double? width,
        double? height)
    {
        if (width is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Image width must be positive.");
        }

        if (height is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Image height must be positive.");
        }

        if (width.HasValue && height.HasValue)
        {
            return (width.Value, height.Value);
        }

        if (width.HasValue)
        {
            return (width.Value, width.Value * ((double)pixelHeight / pixelWidth));
        }

        if (height.HasValue)
        {
            return (height.Value * ((double)pixelWidth / pixelHeight), height.Value);
        }

        return (pixelWidth, pixelHeight);
    }
}
