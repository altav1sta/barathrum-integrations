using System.Text.Json.Serialization;

namespace Barathrum.GamesSync.Steam.Models.Response;

internal sealed record GetPlayerSummariesResponse
{
    [JsonPropertyName("players")]
    public Player[] Players { get; init; } = [];
}
