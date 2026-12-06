namespace Barathrum.GamesSync.Notion.Models.Filters;

internal sealed record FormulaFilter
{
    public CheckboxFilter? Checkbox { get; init; }
    public DateFilter? Date { get; init; }
    public NumberFilter? Number { get; init; }
    public RichTextFilter? String { get; init; }
}
