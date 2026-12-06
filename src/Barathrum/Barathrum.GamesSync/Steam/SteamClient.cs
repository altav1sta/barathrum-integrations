using System.Web;
using Barathrum.GamesSync.Steam.Models;
using Barathrum.GamesSync.Steam.Models.Response;

namespace Barathrum.GamesSync.Steam;

internal sealed class SteamClient(HttpClient httpClient, SteamConfig config)
{
    public async Task<Game[]> GetGamesList(string steamId, bool includeFreeGames)
    {
        var query = HttpUtility.ParseQueryString("");

        query["key"] = config.ApiKey;
        query["steamid"] = steamId;
        query["format"] = "json";
        query["include_appinfo"] = "1";
        query["include_played_free_game"] = includeFreeGames ? "1" : "0";

        var response = await httpClient.GetAsync($"IPlayerService/GetOwnedGames/v0001?{query}");
        var result = await response.GetFromResponse<SteamApiResponse<GetOwnedGamesResponse>>();

        return result.Response.Games;
    }

    public async Task<Player[]> GetPlayerSummaries(ICollection<string> steamIds)
    {
        var query = HttpUtility.ParseQueryString("");

        query["key"] = config.ApiKey;
        query["steamids"] = string.Join(',', steamIds);
        query["format"] = "json";

        var response = await httpClient.GetAsync($"ISteamUser/GetPlayerSummaries/v0002?{query}");
        var result = await response.GetFromResponse<SteamApiResponse<GetPlayerSummariesResponse>>();

        return result.Response.Players;
    }
}
