# MarkdownToPdf

[![NuGet](https://img.shields.io/nuget/v/MdToPdf.svg)](https://www.nuget.org/packages/MdToPdf)
[![NuGet Downloads](https://img.shields.io/nuget/dt/MdToPdf.svg)](https://www.nuget.org/packages/MdToPdf)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4)](https://dotnet.microsoft.com/en-us/download/dotnet/11.0)

A lightweight library for rendering structured documents (including Markdown) to PDF.

## NuGet

- Package page: [nuget.org/packages/MdToPdf](https://www.nuget.org/packages/MdToPdf)

Install with .NET CLI:

```bash
dotnet add package MdToPdf
```

| Assembly | Project in repo |
| --- | --- |
| `MarkdownToPdf.Core.dll` | `src/MarkdownToPdf.Core` |
| `MarkdownToPdf.Fonts.dll` | `src/MarkdownToPdf.Fonts` |
| `MarkdownToPdf.Markdown.dll` | `src/MarkdownToPdf.Markdown` |

Target frameworks: `net10.0` (LTS) and `net11.0` (STS).

## Quick start

```csharp
using MarkdownToPdf.Core.Document;
using MarkdownToPdf.Core.Rendering;
using MarkdownToPdf.Markdown;

var renderer = new PdfRenderer();

using (var file = File.Create("hello.pdf"))
{
    renderer.RenderMarkdown("# Hello\n\nFrom **MarkdownToPdf**.", file);
}

using var output = File.Create("doc.pdf");
renderer.Render(
    new PdfDocument(new IDocumentElement[]
    {
        Heading.FromText(1, "Title"),
        Paragraph.FromText("Body text."),
    }),
    output);
```

Unicode text requires an embedded TrueType theme (standard Helvetica/Courier stay ASCII-only):

```csharp
var theme = PdfTheme.FromTrueTypeFile("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf");
renderer.RenderMarkdown("Café — naïve résumé", output, theme);
```

Markdown images (`![alt](path.png)`) are supported; relative paths resolve against the Markdown file directory when using `ParseFile` / `RenderMarkdownFromFile`.

## Notes

- Image decode uses **StbImageSharp** (MIT) — no Six Labors license.
- `RenderAsync` observes cancellation during layout and page builds (CPU-bound, no fake `Task.Run`).
- Embedded TTF faces use Identity-H CID fonts for Unicode BMP glyphs present in the font cmap.

## License

MIT. See [`LICENSE.txt`](LICENSE.txt).
