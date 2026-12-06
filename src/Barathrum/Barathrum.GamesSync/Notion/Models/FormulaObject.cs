using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record FormulaObject
{
    public required FormulaObjectType Type { get; init; }
    public bool? Boolean { get; init; }
    public DateTime? Date { get; init; }
    public int? Number { get; init; }
    public string? String { get; init; }
}
