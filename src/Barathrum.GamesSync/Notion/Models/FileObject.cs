using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record FileObject
{
    public required FileObjectType Type { get; init; }
    public NotionFile? File { get; init; }
    public ExternalFile? External { get; init; }
    public string? Emoji { get; init; }
}
