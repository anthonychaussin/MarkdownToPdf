using MarkdownToPdf.Core.Application.Rendering;
using MarkdownToPdf.Core.Document;
using MarkdownToPdf.Core.Layout;

namespace MarkdownToPdf.Core.Rendering;

/// <summary>
/// High-level entry point for rendering <see cref="PdfDocument"/> instances to PDF.
/// The renderer is stateless and thread-safe; a single instance can be reused to
/// render many documents concurrently.
/// </summary>
/// <remarks>
/// All render paths write PDF data progressively to the supplied output <see cref="Stream"/>
/// (or file). No intermediate byte array containing the full document is ever
/// materialized, which keeps peak memory bounded regardless of document size.
/// Pooled buffers (<see cref="System.Buffers.ArrayPool{T}"/>) are used for transient
/// per-object payloads and are returned to the pool on both success and failure paths.
/// </remarks>
public sealed class PdfRenderer
{
    private readonly DocumentRenderPipeline _pipeline;

    /// <summary>
    /// Initializes a new <see cref="PdfRenderer"/> using the default layout engine
    /// and PDF writer.
    /// </summary>
    public PdfRenderer()
        : this(new DocumentRenderPipeline(
            new LayoutEngine(new BarcodeGenerator()),
            new PdfWriter()))
    {
    }

    internal PdfRenderer(DocumentRenderPipeline pipeline)
    {
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
    }

    /// <summary>
    /// Renders <paramref name="document"/> as a PDF directly to <paramref name="output"/>
    /// using default renderer options.
    /// </summary>
    public void Render(PdfDocument document, Stream output)
    {
        Render(document, output, options: null);
    }

    /// <summary>
    /// Renders <paramref name="document"/> as a PDF directly to <paramref name="output"/>.
    /// </summary>
    public void Render(PdfDocument document, Stream output, PdfRendererOptions? options)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(output);
        EnsureWritableStream(output);

        _pipeline.Render(document, output, options);
    }

    /// <summary>
    /// Renders <paramref name="document"/> to the file located at <paramref name="filePath"/>.
    /// Any existing file at that location is overwritten.
    /// </summary>
    public void Render(PdfDocument document, string filePath)
    {
        Render(document, filePath, options: null);
    }

    /// <summary>
    /// Renders <paramref name="document"/> to the file located at <paramref name="filePath"/>
    /// with the supplied renderer options.
    /// </summary>
    public void Render(PdfDocument document, string filePath, PdfRendererOptions? options)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        using var stream = CreateFileStream(filePath, useAsync: false);
        _pipeline.Render(document, stream, options);
    }

    /// <summary>
    /// Asynchronously renders <paramref name="document"/> to <paramref name="output"/>
    /// using default renderer options.
    /// </summary>
    /// <remarks>
    /// Observes <paramref name="cancellationToken"/> during layout and page content
    /// generation. Work is CPU-bound and runs on the calling context (no thread-pool hop).
    /// </remarks>
    public Task RenderAsync(PdfDocument document, Stream output, CancellationToken cancellationToken = default)
    {
        return RenderAsync(document, output, options: null, cancellationToken);
    }

    /// <summary>
    /// Asynchronously renders <paramref name="document"/> to <paramref name="output"/>.
    /// </summary>
    public Task RenderAsync(
        PdfDocument document,
        Stream output,
        PdfRendererOptions? options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(output);
        EnsureWritableStream(output);
        return _pipeline.RenderAsync(document, output, options, cancellationToken);
    }

    /// <summary>
    /// Asynchronously renders <paramref name="document"/> to the file located at
    /// <paramref name="filePath"/> using default renderer options.
    /// </summary>
    public Task RenderAsync(PdfDocument document, string filePath, CancellationToken cancellationToken = default)
    {
        return RenderAsync(document, filePath, options: null, cancellationToken);
    }

    /// <summary>
    /// Asynchronously renders <paramref name="document"/> to the file located at
    /// <paramref name="filePath"/>.
    /// </summary>
    public async Task RenderAsync(
        PdfDocument document,
        string filePath,
        PdfRendererOptions? options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrEmpty(filePath);
        cancellationToken.ThrowIfCancellationRequested();

        await using var stream = CreateFileStream(filePath, useAsync: true);
        await _pipeline.RenderAsync(document, stream, options, cancellationToken).ConfigureAwait(false);
        await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    private static FileStream CreateFileStream(string filePath, bool useAsync)
    {
        return new FileStream(
            filePath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 64 * 1024,
            useAsync: useAsync);
    }

    private static void EnsureWritableStream(Stream output)
    {
        if (!output.CanWrite)
        {
            throw new ArgumentException("The output stream must be writable.", nameof(output));
        }
    }
}
