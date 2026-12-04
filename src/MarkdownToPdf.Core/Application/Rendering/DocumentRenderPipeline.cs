using MarkdownToPdf.Core.Application.Abstractions;
using MarkdownToPdf.Core.Document;
using MarkdownToPdf.Core.Rendering;

namespace MarkdownToPdf.Core.Application.Rendering;

internal sealed class DocumentRenderPipeline(IDocumentLayoutEngine layoutEngine, IPdfDocumentWriter pdfWriter)
{
    private readonly IDocumentLayoutEngine _layoutEngine = layoutEngine ?? throw new ArgumentNullException(nameof(layoutEngine));
    private readonly IPdfDocumentWriter _pdfWriter = pdfWriter ?? throw new ArgumentNullException(nameof(pdfWriter));

    public void Render(
        PdfDocument document,
        Stream output,
        PdfRendererOptions? options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(output);
        cancellationToken.ThrowIfCancellationRequested();

        var layout = _layoutEngine.Layout(document, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _pdfWriter.Write(layout, document.Theme, output, options, cancellationToken);
    }

    public Task RenderAsync(
        PdfDocument document,
        Stream output,
        PdfRendererOptions? options,
        CancellationToken cancellationToken = default)
    {
        // Layout + PDF generation are CPU-bound; run without Task.Run so callers
        // can compose with their own schedulers. Cancellation is observed during
        // layout iteration and parallel page content builds.
        Render(document, output, options, cancellationToken);
        return Task.CompletedTask;
    }
}
