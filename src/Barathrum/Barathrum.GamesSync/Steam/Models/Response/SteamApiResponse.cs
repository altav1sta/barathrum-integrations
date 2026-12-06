namespace Barathrum.GamesSync.Steam.Models.Response;

internal sealed record SteamApiResponse<T>
{
    public required T Response { get; init; }
}
