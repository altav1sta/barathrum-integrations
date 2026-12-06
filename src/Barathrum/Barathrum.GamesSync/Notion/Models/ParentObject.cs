using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record ParentObject
{
    public ParentObjectType? Type { get; init; }
    public Guid? DatabaseId { get; init; }
    public Guid? PageId { get; init; }
    public Guid? BlockId { get; init; }
    public bool? Workspace { get; init; }
}
