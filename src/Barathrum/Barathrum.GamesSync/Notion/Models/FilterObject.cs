using Barathrum.GamesSync.Notion.Models.Filters;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record FilterObject
{
    public FilterObject[]? And { get; init; }
    public FilterObject[]? Or { get; init; }
    public string? Property { get; init; }
    public CheckboxFilter? Checkbox { get; init; }
    public DateFilter? Date { get; init; }
    public FilesFilter? Files { get; init; }
    public FormulaFilter? Formula { get; init; }
    public MultiSelectFilter? MultiSelect { get; init; }
    public NumberFilter? Number { get; init; }
    public SelectFilter? People { get; init; }
    public RichTextFilter? PhoneNumber { get; init; }
    public MultiSelectFilter? Relation { get; init; }
    public RichTextFilter? RichText { get; init; }
    public SelectFilter? Select { get; init; }
    public SelectFilter? Status { get; init; }
    public TimestampFilter? Timestamp { get; init; }
    public UniqueIdFilter? UniqueId { get; init; }
}
