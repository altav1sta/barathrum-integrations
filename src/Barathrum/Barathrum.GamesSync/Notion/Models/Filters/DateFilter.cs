using System.Text.Json.Serialization;

namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record DateFilter
{
    public DateTime? After { get; init; }
    public DateTime? Before { get; init; }

    [JsonPropertyName("equals")]
    public DateTime? EqualTo { get; init; }

    public bool? IsEmpty { get; init; }
    public bool? IsNotEmpty { get; init; }
    public object? NextMonth { get; init; }
    public object? NextWeek { get; init; }
    public object? NextYear { get; init; }
    public DateTime? OnOrAfter { get; init; }
    public DateTime? OnOrBefore { get; init; }
    public object? PastMonth { get; init; }
    public object? PastWeek { get; init; }
    public object? PastYear { get; init; }
    public object? ThisWeek { get; init; }
}
