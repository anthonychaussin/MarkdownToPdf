namespace MarkdownToPdf.Core.Document;

/// <summary>
/// Page margins in PDF points (left, top, right, bottom).
/// </summary>
public readonly struct Margins
{
    /// <summary>Left margin in PDF points.</summary>
    public double Left { get; }

    /// <summary>Top margin in PDF points.</summary>
    public double Top { get; }

    /// <summary>Right margin in PDF points.</summary>
    public double Right { get; }

    /// <summary>Bottom margin in PDF points.</summary>
    public double Bottom { get; }

    /// <summary>
    /// Creates page margins.
    /// </summary>
    /// <param name="left">Non-negative left margin.</param>
    /// <param name="top">Non-negative top margin.</param>
    /// <param name="right">Non-negative right margin.</param>
    /// <param name="bottom">Non-negative bottom margin.</param>
    /// <exception cref="ArgumentOutOfRangeException">Any margin is negative.</exception>
    public Margins(double left, double top, double right, double bottom)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(left);
        ArgumentOutOfRangeException.ThrowIfNegative(top);
        ArgumentOutOfRangeException.ThrowIfNegative(right);
        ArgumentOutOfRangeException.ThrowIfNegative(bottom);

        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
    }

    /// <summary>
    /// Creates equal margins on all four sides.
    /// </summary>
    /// <param name="value">Non-negative margin applied to every side.</param>
    public static Margins Uniform(double value)
    {
        return new Margins(value, value, value, value);
    }
}
