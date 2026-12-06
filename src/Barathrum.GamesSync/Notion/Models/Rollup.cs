namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Rollup
{
    public required string Function { get; init; }
    public required string RelationPropertyId { get; init; }
    public required string RelationPropertyName { get; init; }
    public required string RollupPropertyId { get; init; }
    public required string RollupPropertyName { get; init; }
}
