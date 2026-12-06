namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Status
{
    public required SelectOption[] Options { get; init; }
    public required SelectOptionsGroup[] Groups { get; init; }
}
