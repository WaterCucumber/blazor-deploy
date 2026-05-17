using Microsoft.Extensions.Hosting;
using Shared.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace Shared.Util
{
    public static class GameData
    {
        private static List<GameModel>? CachedData;

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static async Task<List<GameModel>> GetData(HttpClient http, bool useCache = true)
        {
            if (useCache && CachedData != null) return CachedData;

            var data = await http.GetFromJsonAsync<List<GameModel>>(Paths.GameDataJson);
            CachedData = data ?? [];

            return CachedData;
        }
        public static List<GameModel> GetData(string json, bool useCache = true)
        {
            if (useCache && CachedData != null) return CachedData;

            CachedData = JsonSerializer.Deserialize<List<GameModel>>(json, options) ?? [];
            return CachedData;
        }

        public static GameModel? GetModelByName(string json, string name)
        {
            return GetData(json).SingleOrDefault(g => g?.Name == name);
        }
        public static async Task<GameModel?> GetModelByName(HttpClient http, string name)
        {
            return (await GetData(http)).SingleOrDefault(g => g?.Name == name);
        }
    }
}
