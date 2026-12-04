using System.Text;
using MarkdownToPdf.Core.Document;

namespace MarkdownToPdf.Markdown.Application.Abstractions;

/// <summary>
/// Parses Markdown input into a <see cref="PdfDocument"/>.
/// </summary>
public interface IMarkdownDocumentParser
{
    /// <summary>
    /// Parses Markdown text into a document.
    /// </summary>
    /// <param name="markdown">Markdown source text.</param>
    /// <param name="theme">Optional theme applied to the resulting document.</param>
    PdfDocument Parse(string markdown, PdfTheme? theme = null);

    /// <summary>
    /// Parses Markdown from a readable stream.
    /// </summary>
    /// <param name="markdownStream">Readable stream containing Markdown bytes.</param>
    /// <param name="theme">Optional theme.</param>
    /// <param name="encoding">Text encoding used to decode the stream (defaults to UTF-8).</param>
    PdfDocument Parse(Stream markdownStream, PdfTheme? theme = null, Encoding? encoding = null);

    /// <summary>
    /// Parses Markdown from a file path.
    /// </summary>
    /// <param name="path">Path to a Markdown source file.</param>
    /// <param name="theme">Optional theme.</param>
    /// <param name="encoding">Text encoding used to decode the file (defaults to UTF-8).</param>
    PdfDocument ParseFile(string path, PdfTheme? theme = null, Encoding? encoding = null);
}
