using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record PageProperty
{
    public string? Id { get; init; }
    public PropertyType? Type { get; init; }
    public bool? Checkbox { get; init; }
    public User? CreatedBy { get; init; }
    public DateTime? CreatedTime { get; init; }
    public Date? Date { get; init; }
    public string? Email { get; init; }
    public FileObject[]? Files { get; init; }
    public FormulaObject? Formula { get; init; }
    public bool? HasMore { get; init; }
    public User? LastEditedBy { get; init; }
    public DateTime? LastEditedTime { get; init; }
    public SelectOption[]? MultiSelect { get; init; }
    public int? Number { get; init; }
    public User[]? People { get; init; }
    public string? PhoneNumber { get; init; }
    public Page[]? Relation { get; init; }
    public RichTextObject[]? RichText { get; init; }
    public RollupObject? Rollup { get; init; }
    public SelectOption? Select { get; init; }
    public SelectOption? Status { get; init; }
    public RichTextObject[]? Title { get; init; }
    public string? Url { get; init; }
    public UniqueId? UniqueId { get; init; }
    public Verification? Verification { get; init; }
}
