namespace Barathrum.GamesSync.Notion.Models.Blocks;

internal sealed record Block
{
    public required string Object { get; init; }
    public required string Id { get; init; }
    public ParentObject? Parent { get; init; }
    public string? Type { get; init; }
}
