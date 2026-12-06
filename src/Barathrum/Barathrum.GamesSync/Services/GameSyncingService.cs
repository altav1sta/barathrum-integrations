using Barathrum.GamesSync.Notion;
using Barathrum.GamesSync.Notion.Enums;
using Barathrum.GamesSync.Notion.Models;
using Barathrum.GamesSync.Notion.Models.Blocks;
using Barathrum.GamesSync.Steam;
using Barathrum.GamesSync.Steam.Models;

namespace Barathrum.GamesSync.Services;

internal sealed class GameSyncingService(
    SteamClient steamClient,
    SteamConfig steamConfig,
    NotionClient notionClient,
    NotionConfig notionConfig)
{
    public async Task ClearNotionDatabase(Guid databaseId)
    {
        Console.WriteLine("Deleting all records in Notion database...");

        var pages = await notionClient.QueryDatabase(databaseId, []);
        var counter = 1;

        foreach (var page in pages)
        {
            Console.Write("\rDeleting page {0} out of {1}", counter, pages.Length);
            counter++;
            await notionClient.DeletePage(page.Id!);
        }

        Console.WriteLine();
    }

    public async Task<Player[]> GetSteamAccounts()
    {
        Console.WriteLine("Getting accounts info from Steam...");

        var accounts = await steamClient.GetPlayerSummaries(steamConfig.Accounts.All);

        return accounts;
    }

    public async Task<Dictionary<string, Game[]>> GetAccountsGames()
    {
        Console.WriteLine("Getting available games from Steam accounts...");

        var counter = 1;
        var accounts = steamConfig.Accounts.All;
        var accountsGames = new Dictionary<string, Game[]>(accounts.Length);

        foreach (var account in accounts)
        {
            Console.Write("\rGetting games for account {0} out of {1}", counter, accounts.Length);
            counter++;

            var allGames = await steamClient.GetGamesList(account, true);
            var paidGames = await steamClient.GetGamesList(account, false);
            var paidGamesIds = paidGames.Select(x => x.AppId).ToHashSet();

            foreach (var game in allGames)
            {
                if (!paidGamesIds.Contains(game.AppId))
                {
                    game.IsFreeToPlay = true;
                }
            }

            accountsGames[account] = allGames;
        }

        Console.WriteLine();

        return accountsGames;
    }

    public async Task AddAccountsToNotion(Player[] players)
    {
        Console.WriteLine("Adding accounts to Notion database...");

        var counter = 1;

        foreach (var player in players)
        {
            Console.Write("\rAdding account {0} out of {1}", counter, players.Length);
            counter++;

            var properties = new Dictionary<string, PageProperty>
            {
                {
                    "Name",
                    new()
                    {
                        Type = PropertyType.Title,
                        Title =
                        [
                            new()
                            {
                                Type = RichTextObjectType.Text, Text = new() { Content = player.Name }
                            }
                        ]
                    }
                },
                {
                    "AccountId",
                    new()
                    {
                        Type = PropertyType.RichText,
                        RichText =
                        [
                            new()
                            {
                                Type = RichTextObjectType.Text, Text = new() { Content = player.SteamId }
                            }
                        ]
                    }
                },
                {
                    "Platform",
                    new()
                    {
                        Type = PropertyType.Select,
                        Select = new() { Name = "Steam" }
                    }
                },
            };
            var image = new ImageBlock
            {
                Type = "image",
                Image = new()
                {
                    Type = FileObjectType.External,
                    External = new() { Url = player.AvatarFullUrl }
                }
            };

            var page = await notionClient.CreatePage(notionConfig.AccountsDbId, properties);
            _ = await notionClient.AppendBlockChildren(page.Id!, [image]);
        }

        Console.WriteLine();
    }

    public async Task AddGamesToNotion(Dictionary<string, Game[]> accountsGames)
    {
        var gamesByIds = GetGamesByIds(accountsGames);
        var gamesAccounts = GetAvailableAccountsForGames(accountsGames);
        var accountsPageIds = await GetNotionPageIdsForAccounts();

        Console.WriteLine("Adding games to Notion database...");

        var counter = 1;

        foreach (var gameAccounts in gamesAccounts)
        {
            Console.Write("\rAdding game {0} out of {1}", counter, gamesAccounts.Count);
            counter++;

            var properties = new Dictionary<string, PageProperty>
            {
                {
                    "Shared Accounts",
                    new()
                    {
                        Type = PropertyType.Relation,
                        Relation = gameAccounts.Value.Select(x => new Page { Id = accountsPageIds[x] }).ToArray()
                    }
                },
                {
                    "Paid",
                    new()
                    {
                        Type = PropertyType.Checkbox,
                        Checkbox = !gamesByIds[gameAccounts.Key].IsFreeToPlay
                    }
                },
                {
                    "appId", new()
                    {
                        Type = PropertyType.Number,
                        Number = gameAccounts.Key
                    }
                },
                {
                    "Installed",
                    new()
                    {
                        Type = PropertyType.Checkbox,
                        Checkbox = false
                    }
                },
                {
                    "Name",
                    new()
                    {
                        Type = PropertyType.Title,
                        Title =
                        [
                            new()
                            {
                                Type = RichTextObjectType.Text,
                                Text = new() { Content = gamesByIds[gameAccounts.Key].Name! }
                            }
                        ]
                    }
                }
            };

            _ = await notionClient.CreatePage(notionConfig.GamesDbId, properties);
        }

        Console.WriteLine();
    }


    private static Dictionary<int, Game> GetGamesByIds(Dictionary<string, Game[]> accountsGames)
    {
        var result = accountsGames
            .SelectMany(x => x.Value)
            .DistinctBy(x => x.AppId)
            .ToDictionary(x => x.AppId);

        return result;
    }

    private Dictionary<int, List<string>> GetAvailableAccountsForGames(Dictionary<string, Game[]> accountsGames)
    {
        var gamesAccounts = new Dictionary<int, List<string>>();

        foreach (var accountGames in accountsGames)
        {
            var isPersonalAccount = steamConfig.Accounts.Personal.Contains(accountGames.Key);

            foreach (var game in accountGames.Value)
            {
                if (gamesAccounts.TryGetValue(game.AppId, out var value))
                {
                    if (!isPersonalAccount)
                    {
                        value.Add(accountGames.Key);
                    }
                }
                else
                {
                    gamesAccounts[game.AppId] = isPersonalAccount ? [] : [accountGames.Key];
                }
            }
        }

        return gamesAccounts;
    }

    private async Task<Dictionary<string, string>> GetNotionPageIdsForAccounts()
    {
        Console.WriteLine("Getting \"Game Accounts\" database info from Notion...");

        var db = await notionClient.GetDatabase(notionConfig.AccountsDbId);

        Console.WriteLine("Querying accounts pages from Notion...");

        var filterProperties = new[] { db.Properties["AccountId"].Id! };
        var pages = await notionClient.QueryDatabase(notionConfig.AccountsDbId, filterProperties);
        var result = pages.ToDictionary(x => x.Properties!["AccountId"]!.RichText![0]!.Text!.Content, x => x.Id!);

        return result;
    }
}
