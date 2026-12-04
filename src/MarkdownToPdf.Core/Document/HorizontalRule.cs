namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A horizontal rule (separator line) spanning the content width.
/// </summary>
public sealed class HorizontalRule : IDocumentElement
{
    /// <summary>Stroke thickness in PDF points.</summary>
    public double Thickness { get; }

    /// <summary>
    /// Creates a horizontal rule.
    /// </summary>
    /// <param name="thickness">Positive stroke thickness in PDF points.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="thickness"/> is not positive.</exception>
    public HorizontalRule(double thickness = 1)
    {
        if (thickness <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(thickness), "Thickness must be positive.");
        }

        Thickness = thickness;
    }
}
