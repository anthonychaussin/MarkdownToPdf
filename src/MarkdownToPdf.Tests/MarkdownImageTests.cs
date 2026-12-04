using MarkdownToPdf.Core.Document;
using MarkdownToPdf.Markdown;

namespace MarkdownToPdf.Tests;

public sealed class MarkdownImageTests
{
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
    public void Parse_WholeLineImage_Creates_PdfImage()
    {
        var dir = Path.Combine(Path.GetTempPath(), $"mdtopdf-img-{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        var imagePath = Path.Combine(dir, "dot.png");
        File.WriteAllBytes(imagePath, RedPng);

        try
        {
            var parser = new MarkdownDocumentParser();
            var doc = parser.Parse($"![dot]({imagePath})", theme: null, imageBasePath: dir);

            Assert.Single(doc.Elements);
            Assert.IsType<PdfImage>(doc.Elements[0]);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void ParseFile_Resolves_Relative_Image_Path()
    {
        var dir = Path.Combine(Path.GetTempPath(), $"mdtopdf-img-{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        var imagePath = Path.Combine(dir, "dot.png");
        var mdPath = Path.Combine(dir, "doc.md");
        File.WriteAllBytes(imagePath, RedPng);
        File.WriteAllText(mdPath, "Before\n\n![dot](dot.png)\n\nAfter");

        try
        {
            var parser = new MarkdownDocumentParser();
            var doc = parser.ParseFile(mdPath);

            Assert.Equal(3, doc.Elements.Count);
            Assert.IsType<Paragraph>(doc.Elements[0]);
            Assert.IsType<PdfImage>(doc.Elements[1]);
            Assert.IsType<Paragraph>(doc.Elements[2]);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
