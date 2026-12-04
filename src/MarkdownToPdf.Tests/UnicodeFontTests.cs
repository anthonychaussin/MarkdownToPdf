using System.Text;
using MarkdownToPdf.Core.Document;
using MarkdownToPdf.Core.Rendering;
using MarkdownToPdf.Fonts;

namespace MarkdownToPdf.Tests;

public sealed class UnicodeFontTests
{
    private static readonly string DejaVuSans = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf";

    [Fact]
    public void MeasureText_TrueType_Supports_Latin1()
    {
        Assert.True(File.Exists(DejaVuSans), "DejaVuSans.ttf must be available in the CI image.");
        var font = PdfFont.FromTrueTypeFile(DejaVuSans);
        var width = FontMetrics.MeasureText(font, 12, "Café");
        Assert.True(width > 0);
    }

    [Fact]
    public void Render_TrueType_Emits_Cid_Hex_For_Unicode()
    {
        Assert.True(File.Exists(DejaVuSans), "DejaVuSans.ttf must be available in the CI image.");
        var theme = PdfTheme.FromTrueTypeFile(DejaVuSans);
        var document = new PdfDocument(
            [Paragraph.FromText("Café")],
            theme);

        var renderer = new PdfRenderer();
        using var stream = new MemoryStream();
        renderer.Render(document, stream);
        var content = Encoding.ASCII.GetString(stream.ToArray());

        Assert.Contains("/Subtype /Type0", content, StringComparison.Ordinal);
        Assert.Contains("/Encoding /Identity-H", content, StringComparison.Ordinal);
        Assert.Contains("/CIDFontType2", content, StringComparison.Ordinal);
        Assert.DoesNotContain("(Café)", content, StringComparison.Ordinal);
        Assert.Contains("<", content, StringComparison.Ordinal);
        Assert.Contains("> Tj", content, StringComparison.Ordinal);
    }
}
