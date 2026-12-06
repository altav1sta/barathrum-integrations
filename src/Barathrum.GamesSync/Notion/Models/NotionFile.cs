namespace Barathrum.GamesSync.Notion.Models;

internal sealed record NotionFile
{
    public required string Url { get; init; }
    public required DateTime ExpiryTime { get; init; }
}
