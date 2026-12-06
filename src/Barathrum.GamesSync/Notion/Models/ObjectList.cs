namespace Barathrum.GamesSync.Notion.Models;

internal sealed record ObjectList<T>
{
    public string? Object { get; init; }
    public T[]? Results { get; init; }
    public string? NextCursor { get; init; }
    public bool? HasMore { get; init; }
    public string? Type { get; init; }
    public object? PageOrDatabase { get; init; }
    public object? Block { get; init; }
}
