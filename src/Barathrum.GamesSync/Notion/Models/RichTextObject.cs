using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record RichTextObject
{
    public required RichTextObjectType Type { get; init; }
    public Text? Text { get; init; }
    public Mention? Mention { get; init; }
    public Equation? Equation { get; init; }
    public Annotation? Annotations { get; init; }
    public string? PlainText { get; init; }
    public string? Href { get; init; }
}
