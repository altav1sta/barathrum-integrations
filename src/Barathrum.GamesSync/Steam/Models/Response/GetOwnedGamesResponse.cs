using System.Text.Json.Serialization;

namespace Barathrum.GamesSync.Steam.Models.Response;

internal sealed record GetOwnedGamesResponse
{
    [JsonPropertyName("game_count")]
    public int GameCount { get; init; }

    [JsonPropertyName("games")]
    public Game[] Games { get; init; } = [];
}
