using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Owner
{
    public OwnerType? Type { get; init; }
    public bool? Workspace { get; init; }
    public bool? User { get; init; }
}
