using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record SelectOption
{
    public string? Id { get; init; }
    public string? Name { get; init; }
    public Color? Color { get; init; }
}
