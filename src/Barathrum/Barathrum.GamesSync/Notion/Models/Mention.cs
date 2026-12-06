using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Mention
{
    public required MentionType Type { get; init; }
}
