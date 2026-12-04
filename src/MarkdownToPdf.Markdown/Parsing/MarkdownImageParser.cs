using System.Text.RegularExpressions;
using MarkdownToPdf.Core.Document;

namespace MarkdownToPdf.Markdown;

internal static partial class MarkdownImageParser
{
    [GeneratedRegex(@"^!\[([^\]]*)\]\(([^)\s]+)(?:\s+""([^""]*)"")?\)$", RegexOptions.CultureInvariant)]
    private static partial Regex WholeLineImageRegex();

    [GeneratedRegex(@"!\[([^\]]*)\]\(([^)\s]+)(?:\s+""([^""]*)"")?\)", RegexOptions.CultureInvariant)]
    private static partial Regex InlineImageRegex();

    public static bool IsWholeLineImage(string line) => WholeLineImageRegex().IsMatch(line.Trim());

    public static bool TryCreateImageElement(string line, string? imageBasePath, out PdfImage image)
    {
        image = null!;
        var match = WholeLineImageRegex().Match(line.Trim());
        if (!match.Success)
        {
            return false;
        }

        image = LoadImage(match.Groups[2].Value, imageBasePath);
        return true;
    }

    public static bool ContainsInlineImage(string text) => InlineImageRegex().IsMatch(text);

    public static void AppendParagraphSegments(
        string text,
        ParagraphAlignment alignment,
        string? imageBasePath,
        List<IDocumentElement> elements)
    {
        var matches = InlineImageRegex().Matches(text);
        if (matches.Count == 0)
        {
            elements.Add(new Paragraph(InlineMarkdownParser.Parse(text), alignment));
            return;
        }

        var cursor = 0;
        foreach (Match match in matches)
        {
            if (match.Index > cursor)
            {
                var before = text[cursor..match.Index];
                if (!string.IsNullOrWhiteSpace(before))
                {
                    elements.Add(new Paragraph(InlineMarkdownParser.Parse(before.Trim()), alignment));
                }
            }

            elements.Add(LoadImage(match.Groups[2].Value, imageBasePath));
            cursor = match.Index + match.Length;
        }

        if (cursor < text.Length)
        {
            var after = text[cursor..];
            if (!string.IsNullOrWhiteSpace(after))
            {
                elements.Add(new Paragraph(InlineMarkdownParser.Parse(after.Trim()), alignment));
            }
        }
    }

    private static PdfImage LoadImage(string rawPath, string? imageBasePath)
    {
        var path = ResolvePath(rawPath.Trim(), imageBasePath);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Markdown image file not found: '{path}'.", path);
        }

        return PdfImage.FromFile(path);
    }

    private static string ResolvePath(string rawPath, string? imageBasePath)
    {
        if (Path.IsPathRooted(rawPath))
        {
            return rawPath;
        }

        if (!string.IsNullOrWhiteSpace(imageBasePath))
        {
            return Path.GetFullPath(Path.Combine(imageBasePath, rawPath));
        }

        return Path.GetFullPath(rawPath);
    }
}
