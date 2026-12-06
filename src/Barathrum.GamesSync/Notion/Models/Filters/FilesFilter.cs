namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record FilesFilter
{
    public bool? IsEmpty { get; init; }
    public bool? IsNotEmpty { get; init; }
}
