namespace MarkdownToPdf.Core.Document;

/// <summary>
/// Typographic style applied to an <see cref="InlineRun"/>.
/// </summary>
public enum TextStyle
{
    /// <summary>Regular (roman) body text.</summary>
    Regular = 0,

    /// <summary>Bold text.</summary>
    Bold = 1,

    /// <summary>Italic text.</summary>
    Italic = 2,

    /// <summary>Monospace (fixed-width) text.</summary>
    Monospace = 3
}
