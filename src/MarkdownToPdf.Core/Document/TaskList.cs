namespace MarkdownToPdf.Core.Document;

/// <summary>
/// A checklist of <see cref="TaskItem"/> entries.
/// </summary>
public sealed class TaskList : IDocumentElement
{
    /// <summary>Items in document order.</summary>
    public IReadOnlyList<TaskItem> Items { get; }

    /// <summary>
    /// Creates a task list.
    /// </summary>
    /// <param name="items">Non-empty list of task items.</param>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="items"/> is empty.</exception>
    public TaskList(IReadOnlyList<TaskItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            throw new ArgumentException("Task list must contain at least one item.", nameof(items));
        }

        Items = [.. items];
    }
}
