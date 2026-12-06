using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record RollupObject
{
    public RollupObjectType? Type { get; init; }
    public string? Function { get; init; }
    public object? Array { get; init; }
    public object? Date { get; init; }
    public object? Incomplete { get; init; }
    public int? Number { get; init; }
    public object? Unsupported { get; init; }
}
