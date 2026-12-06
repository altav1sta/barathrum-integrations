using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Web;
using Barathrum.GamesSync.Notion.Enums;
using Barathrum.GamesSync.Notion.Models;
using Barathrum.GamesSync.Notion.Models.Blocks;

namespace Barathrum.GamesSync.Notion;

internal sealed class NotionClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };


    public async Task<ObjectList<Block>> AppendBlockChildren<T>(string blockId, T[] children, string? after = null)
    {
        var url = $"v1/blocks/{blockId}/children";

        var response = await httpClient.PatchAsJsonAsync(url, new { children, after }, _jsonOptions);
        var result = await response.GetFromResponse<ObjectList<Block>>(_jsonOptions);

        return result;
    }

    public Task<Page> CreatePage(Guid databaseId, Dictionary<string, PageProperty> properties, FileObject? cover = null)
    {
        return CreatePage<object>(databaseId, properties, null, cover);
    }

    private async Task<Page> CreatePage<T>(
        Guid databaseId,
        Dictionary<string, PageProperty> properties,
        T[]? children,
        FileObject? cover = null)
    {
        const string url = "v1/pages";

        var parent = new ParentObject
        {
            Type = ParentObjectType.DatabaseId,
            DatabaseId = databaseId
        };

        var response = await httpClient.PostAsJsonAsync(url, new { parent, properties, children, cover }, _jsonOptions);
        var result = await response.GetFromResponse<Page>(_jsonOptions);

        return result;
    }

    public async Task DeletePage(string pageId)
    {
        var url = $"v1/pages/{pageId}";

        var response = await httpClient.PatchAsJsonAsync(url, new { in_trash = true }, _jsonOptions);
        _ = await response.GetFromResponse<Page>(_jsonOptions);
    }

    public async Task<Database> GetDatabase(Guid databaseId)
    {
        var response = await httpClient.GetAsync($"v1/databases/{databaseId}");
        var result = await response.GetFromResponse<Database>(_jsonOptions);

        return result;
    }

    public async Task<Page[]> QueryDatabase(
        Guid databaseId,
        string[]? filterProperties = null,
        FilterObject? filter = null,
        SortObject[]? sorts = null)
    {
        var url = $"v1/databases/{databaseId}/query/";

        if (filterProperties is not null)
        {
            var query = HttpUtility.ParseQueryString("");

            foreach (var property in filterProperties.DefaultIfEmpty(""))
            {
                query.Add("filter_properties", property);
            }

            url = $"{url}?{query}";
        }

        var result = new List<Page>();
        string? startCursor = null;

        while (true)
        {
            var response = await httpClient.PostAsJsonAsync(
                url,
                new { filter, sorts, start_cursor = startCursor },
                _jsonOptions);

            var partialResult = await response.GetFromResponse<ObjectList<Page>>(_jsonOptions);

            result.AddRange(partialResult.Results!);
            startCursor = partialResult.NextCursor;

            if (partialResult.HasMore == false)
            {
                break;
            }
        }

        return [.. result];
    }
}
