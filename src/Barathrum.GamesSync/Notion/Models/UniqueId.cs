namespace Barathrum.GamesSync.Notion.Models;

internal sealed record UniqueId
{
    public required int Number { get; init; }
    public string? Prefix { get; init; }
}
