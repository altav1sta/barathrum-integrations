namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Select
{
    public required SelectOption[] Options { get; init; }
}
