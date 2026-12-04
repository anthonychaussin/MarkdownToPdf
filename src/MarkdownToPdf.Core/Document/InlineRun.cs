namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A contiguous span of text rendered with a single <see cref="TextStyle"/>.
/// </summary>
/// <param name="Text">Text content of the run.</param>
/// <param name="Style">Style applied when measuring and drawing the run.</param>
public sealed record InlineRun(string Text, TextStyle Style)
{
    /// <summary>
    /// Creates a regular-style inline run.
    /// </summary>
    /// <param name="text">Text content of the run.</param>
    public InlineRun(string text) : this(text, TextStyle.Regular)
    {
    }
}
