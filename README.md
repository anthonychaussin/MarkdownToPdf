# MarkdownToPdf

[![NuGet](https://img.shields.io/nuget/v/MdToPdf.svg)](https://www.nuget.org/packages/MdToPdf)
[![NuGet Downloads](https://img.shields.io/nuget/dt/MdToPdf.svg)](https://www.nuget.org/packages/MdToPdf)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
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

Target frameworks: `net8.0` and `net11.0`.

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

## Current limitations

- Text rendering is ASCII-only for now (WinAnsi / standard or embedded TTF glyphs in the 32–126 range).
- `RenderAsync` / `RenderMarkdownAsync` offload the synchronous pipeline on a thread-pool thread; cancellation is checked at entry, not mid-layout.

## Building from source

Release builds need a [Six Labors](https://sixlabors.com/pricing/) license key because of `SixLabors.ImageSharp` 3.2+. Open-source projects can request a free community key at [licensing.sixlabors.com](https://licensing.sixlabors.com) for assemblies `MarkdownToPdf.Core`, `MarkdownToPdf`, and `MarkdownToPdf.Tests`. Then either:

```bash
export SIXLABORS_LICENSE_KEY='<full issued license string>'
dotnet build -c Release
```

or place a `sixlabors.lic` file in the repo (assembly-scoped community keys may be committed). Debug builds warn but still compile without a key.

## License

MIT. See [`LICENSE.txt`](LICENSE.txt).
