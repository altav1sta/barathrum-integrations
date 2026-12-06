using System.Text.Json.Serialization;

namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record SelectFilter
{
    [JsonPropertyName("equals")]
    public string? EqualTo { get; init; }

    public string? DoesNotEqual { get; init; }
    public bool? IsEmpty { get; init; }
    public bool? IsNotEmpty { get; init; }
}
