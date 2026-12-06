namespace Barathrum.GamesSync.Notion.Models;

internal sealed record SortObject
{
    public string? Property { get; init; }
    public string? Timestamp { get; init; }
    public required string Direction { get; init; }
}
