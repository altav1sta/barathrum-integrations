namespace Barathrum.GamesSync.Notion.Models.Blocks;

internal sealed record ImageBlock
{
    public string? Type { get; init; }
    public FileObject? Image { get; init; }
}
