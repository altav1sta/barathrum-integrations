namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record MultiSelectFilter
{
    public string? Contains { get; init; }
    public string? DoesNotContain { get; init; }
    public bool? IsEmpty { get; init; }
    public bool? IsNotEmpty { get; init; }
}
