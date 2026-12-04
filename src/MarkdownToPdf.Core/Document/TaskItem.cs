namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A single checkbox item within a <see cref="TaskList"/>.
/// </summary>
public sealed class TaskItem
{
    /// <summary>Inline runs that form the item text.</summary>
    public IReadOnlyList<InlineRun> Inlines { get; }

    /// <summary><see langword="true"/> when the checkbox is checked.</summary>
    public bool IsChecked { get; }

    /// <summary>
    /// Creates a task item.
    /// </summary>
    /// <param name="inlines">Non-empty list of inline runs.</param>
    /// <param name="isChecked">Whether the checkbox is checked.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inlines"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="inlines"/> is empty.</exception>
    public TaskItem(IReadOnlyList<InlineRun> inlines, bool isChecked)
    {
        ArgumentNullException.ThrowIfNull(inlines);
        if (inlines.Count == 0)
        {
            throw new ArgumentException("Task item must contain at least one inline run.", nameof(inlines));
        }

        Inlines = [.. inlines];
        IsChecked = isChecked;
    }
}
