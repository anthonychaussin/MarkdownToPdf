namespace MarkdownToPdf.Core.Document;

/// <summary>
/// QR code error-correction capacity (ISO/IEC 18004).
/// </summary>
public enum QrErrorCorrectionLevel
{
    /// <summary>~7% recovery capacity.</summary>
    L,

    /// <summary>~15% recovery capacity (default).</summary>
    M,

    /// <summary>~25% recovery capacity.</summary>
    Q,

    /// <summary>~30% recovery capacity.</summary>
    H
}
