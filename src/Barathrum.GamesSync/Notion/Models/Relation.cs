namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Relation
{
    public required Guid DatabaseId { get; init; }
    public required string SyncedPropertyId { get; init; }
    public required string SyncedPropertyName { get; init; }
}
