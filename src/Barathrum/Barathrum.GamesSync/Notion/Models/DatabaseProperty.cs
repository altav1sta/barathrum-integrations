using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record DatabaseProperty
{
    public string? Id { get; init; }
    public PropertyType? Type { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public object? Checkbox { get; init; }
    public object? CreatedBy { get; init; }
    public object? CreatedTime { get; init; }
    public object? Date { get; init; }
    public object? Email { get; init; }
    public object? Files { get; init; }
    public Equation? Formula { get; init; }
    public object? LastEditedBy { get; init; }
    public object? LastEditedTime { get; init; }
    public Select? MultiSelect { get; init; }
    public Number? Number { get; init; }
    public object? People { get; init; }
    public object? PhoneNumber { get; init; }
    public Relation? Relation { get; init; }
    public object? RichText { get; init; }
    public Rollup? Rollup { get; init; }
    public Select? Select { get; init; }
    public Status? Status { get; init; }
    public object? Title { get; init; }
    public object? Url { get; init; }
}
