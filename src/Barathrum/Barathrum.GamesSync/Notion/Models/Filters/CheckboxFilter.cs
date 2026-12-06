using System.Text.Json.Serialization;

namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record CheckboxFilter
{
    [JsonPropertyName("equals")]
    public bool? EqualTo { get; init; }

    public bool? DoesNotEqual { get; init; }
}
