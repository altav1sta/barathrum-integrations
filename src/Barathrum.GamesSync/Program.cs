using Barathrum.GamesSync.Notion;
using Barathrum.GamesSync.Services;
using Barathrum.GamesSync.Steam;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


Console.WriteLine("Hello, dude!");

// ----------------- configure -----------------------

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddUserSecrets<Program>();

var config = builder.Build();
var services = new ServiceCollection();

var notionConfig = config.GetSection("Notion").Get<NotionConfig>()
    ?? throw new InvalidOperationException("Notion config is null");
var steamConfig = config.GetSection("Steam").Get<SteamConfig>()
    ?? throw new InvalidOperationException("Steam config is null");

services.AddSingleton(notionConfig);
services.AddSingleton(steamConfig);
services.AddTransient<GameSyncingService>();

services.AddHttpClient<NotionClient>(client =>
{
    client.BaseAddress = new(notionConfig.BaseAddress);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("Notion-Version", notionConfig.Version);
    client.DefaultRequestHeaders.Authorization = new("Bearer", notionConfig.Secret);
});
services.AddHttpClient<SteamClient>(client =>
{
    client.BaseAddress = new(steamConfig.BaseAddress);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

var serviceProvider = services.BuildServiceProvider();


// --------------- run the app ------------------------

var syncService = serviceProvider.GetRequiredService<GameSyncingService>();

await syncService.GetSteamAccounts();
await syncService.GetAccountsGames();

await syncService.ClearNotionDatabase(notionConfig.GamesDbId);
await syncService.ClearNotionDatabase(notionConfig.AccountsDbId);

//await syncService.AddAccountsToNotion(accounts);
//await syncService.AddGamesToNotion(accountsGames);


Console.WriteLine("Success. Bye");
