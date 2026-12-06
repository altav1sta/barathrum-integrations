namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Page
{
    public string? Object { get; init; }
    public string? Id { get; init; }
    public DateTime? CreatedTime { get; init; }
    public User? CreatedBy { get; init; }
    public DateTime? LastEditedTime { get; init; }
    public User? LastEditedBy { get; init; }
    public bool? Archived { get; init; }
    public bool? InTrash { get; init; }
    public FileObject? Icon { get; init; }
    public FileObject? Cover { get; init; }
    public Dictionary<string, PageProperty>? Properties { get; init; }
    public ParentObject? Parent { get; init; }
    public string? Url { get; init; }
    public string? String { get; init; }
}
