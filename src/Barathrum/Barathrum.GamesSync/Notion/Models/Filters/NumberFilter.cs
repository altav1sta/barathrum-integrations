using System.Text.Json.Serialization;

namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record NumberFilter
{
    public int? DoesNotEqual { get; init; }

    [JsonPropertyName("equals")]
    public int? EqualTo { get; init; }

    public int? GreaterThan { get; init; }
    public int? GreaterThanOrEqualTo { get; init; }
    public bool? IsEmpty { get; init; }
    public bool? IsNotEmpty { get; init; }
    public int? LessThan { get; init; }
    public int? LessThanOrEqualTo { get; init; }
}
