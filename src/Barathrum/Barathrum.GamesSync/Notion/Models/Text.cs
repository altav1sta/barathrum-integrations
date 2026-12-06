namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Text
{
    public required string Content { get; init; }
    public Link? Link { get; init; }
}
