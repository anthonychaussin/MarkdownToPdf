using MarkdownToPdf.Core.Document;

namespace MarkdownToPdf.Tests;

public sealed class PdfImageTests
{
    // 1x1 red PNG (RGB)
    private static readonly byte[] RedPng =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D,
        0x49, 0x48, 0x44, 0x52, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
        0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53, 0xDE, 0x00, 0x00, 0x00,
        0x0C, 0x49, 0x44, 0x41, 0x54, 0x78, 0xDA, 0x63, 0xF8, 0xCF, 0xC0, 0x00,
        0x00, 0x03, 0x01, 0x01, 0x00, 0xF7, 0x03, 0x41, 0x43, 0x00, 0x00, 0x00,
        0x00, 0x49, 0x45, 0x4E, 0x44, 0xAE, 0x42, 0x60, 0x82
    ];

    [Fact]
    public void Constructor_Validates_Rgb_Length()
    {
        var ex = Assert.Throws<ArgumentException>(() => new PdfImage(2, 2, new byte[3]));
        Assert.Contains("RGB data length", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void FromBytes_Creates_Image_With_Default_Size()
    {
        var image = PdfImage.FromBytes(RedPng);

        Assert.Equal(1, image.PixelWidth);
        Assert.Equal(1, image.PixelHeight);
        Assert.Equal(1, image.Width);
        Assert.Equal(1, image.Height);
        Assert.Equal(3, image.RgbData.Length);
    }

    [Fact]
    public void FromBytes_Computes_Missing_Dimension_With_Aspect_Ratio()
    {
        var rgb = new byte[2 * 1 * 3];
        var image = new PdfImage(2, 1, rgb, width: 100);

        Assert.Equal(100, image.Width);
        Assert.Equal(50, image.Height);
    }
}
