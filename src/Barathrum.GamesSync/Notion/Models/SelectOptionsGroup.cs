using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record SelectOptionsGroup
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required Color Color { get; init; }
    public required string[] OptionIds { get; init; }
}
