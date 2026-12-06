namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Date
{
    public DateTime Start { get; init; }
    public DateTime? End { get; init; }
    public string? TimeZone { get; init; }
}
