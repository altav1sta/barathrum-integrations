namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Database
{
    public required string Object { get; init; }

    public required Guid Id { get; init; }

    public DateTime? CreatedTime { get; init; }

    public User? CreatedBy { get; init; }

    public DateTime? LastEditedTime { get; init; }

    public User? LastEditedBy { get; init; }

    public RichTextObject[]? Title { get; init; }

    public RichTextObject[]? Description { get; init; }

    public FileObject? Icon { get; init; }

    public FileObject? Cover { get; init; }

    public required Dictionary<string, DatabaseProperty> Properties { get; init; }

    public ParentObject? Parent { get; init; }

    public string? Url { get; init; }

    public bool? Archived { get; init; }

    public bool? InTrash { get; init; }

    public bool? IsInline { get; init; }

    public string? PublicUrl { get; init; }
}
