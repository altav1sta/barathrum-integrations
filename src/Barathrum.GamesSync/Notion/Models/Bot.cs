namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Bot
{
    public Owner? Owner { get; init; }
    public string? WorkspaceName { get; init; }
}
