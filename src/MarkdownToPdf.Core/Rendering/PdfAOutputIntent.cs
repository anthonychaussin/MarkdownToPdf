namespace MarkdownToPdf.Core.Rendering;

/// <summary>
/// Output intent describing the ICC profile used for PDF/A color management.
/// </summary>
public sealed class PdfAOutputIntent
{
    /// <summary>
    /// Creates an output intent from an ICC profile.
    /// </summary>
    /// <param name="iccProfile">Non-empty ICC profile bytes.</param>
    /// <param name="outputConditionIdentifier">Non-empty registry identifier for the output condition.</param>
    /// <param name="colorComponents">Number of color components in the profile (1–4; default 3 for RGB).</param>
    /// <param name="info">Optional human-readable description.</param>
    /// <exception cref="ArgumentNullException"><paramref name="iccProfile"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="iccProfile"/> is empty, or <paramref name="outputConditionIdentifier"/> is null or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="colorComponents"/> is outside 1–4.</exception>
    public PdfAOutputIntent(byte[] iccProfile, string outputConditionIdentifier, int colorComponents = 3, string? info = null)
    {
        ArgumentNullException.ThrowIfNull(iccProfile);
        if (iccProfile.Length == 0)
        {
            throw new ArgumentException("ICC profile must not be empty.", nameof(iccProfile));
        }

        if (string.IsNullOrWhiteSpace(outputConditionIdentifier))
        {
            throw new ArgumentException("Output condition identifier is required.", nameof(outputConditionIdentifier));
        }

        if (colorComponents is < 1 or > 4)
        {
            throw new ArgumentOutOfRangeException(nameof(colorComponents), "Color components must be between 1 and 4.");
        }

        IccProfile = iccProfile;
        OutputConditionIdentifier = outputConditionIdentifier;
        Info = info;
        ColorComponents = colorComponents;
    }

    /// <summary>ICC profile bytes embedded in the PDF.</summary>
    public byte[] IccProfile { get; }

    /// <summary>Registry identifier for the output condition (e.g. <c>sRGB</c>).</summary>
    public string OutputConditionIdentifier { get; }

    /// <summary>Optional human-readable description of the output intent.</summary>
    public string? Info { get; }

    /// <summary>Number of color components described by the ICC profile.</summary>
    public int ColorComponents { get; }
}
