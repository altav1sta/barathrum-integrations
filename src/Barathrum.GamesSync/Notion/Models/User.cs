using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record User
{
    public required string Object { get; init; }
    public required Guid Id { get; init; }
    public UserType? Type { get; init; }
    public string? Name { get; init; }
    public string? AvatarUrl { get; init; }
    public Person? Person { get; init; }
    public Bot? Bot { get; init; }
}
