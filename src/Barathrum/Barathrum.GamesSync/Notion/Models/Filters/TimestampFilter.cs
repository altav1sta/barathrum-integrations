using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record TimestampFilter
{
    public required TimestampType Timestamp { get; init; }
    public DateFilter? CreatedTime { get; init; }
    public DateFilter? LastEditedTime { get; init; }
}
