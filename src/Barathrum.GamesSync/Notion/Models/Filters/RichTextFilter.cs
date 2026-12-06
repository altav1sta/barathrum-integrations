using System.Text.Json.Serialization;

namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record RichTextFilter
{
    public string? Contains { get; init; }
    public string? DoesNotContain { get; init; }
    public string? DoesNotEqual { get; init; }
    public string? EndsWith { get; init; }

    [JsonPropertyName("equals")]
    public string? EqualTo { get; init; }

    public bool? IsEmpty { get; init; }
    public bool? IsNotEmpty { get; init; }
    public string? StartsWith { get; init; }
}
