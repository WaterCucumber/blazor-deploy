using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Shared.Models;

namespace Shared.Util
{
    public static class GameData
    {
        public const string DataPath = "data";
        public const string GamePresentPath = "gamepresent";
        public const string GameDataJson = "games-data.json";

        private static List<GameModel>? CachedData;

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static List<GameModel> GetData(IHostEnvironment env, bool useCache = true)
        {
            if (useCache && CachedData != null) return CachedData;

            string filePath = Path.Combine(env.ContentRootPath, "wwwroot", "data", "gamepresent", "games-data.json");
            string json = File.ReadAllText(filePath);
            CachedData = JsonSerializer.Deserialize<List<GameModel>>(json, options) ?? [];
            return CachedData;
        }
        public static List<GameModel> GetData(string json, bool useCache = true)
        {
            if (useCache && CachedData != null) return CachedData;

            CachedData = JsonSerializer.Deserialize<List<GameModel>>(json, options) ?? [];
            return CachedData;
        }

        public static GameModel? GetModelByName(IHostEnvironment env, string name)
        {
            return GetData(env).SingleOrDefault(g => g?.Name == name);
        }

        public static GameModel? GetModelByName(string json, string name)
        {
            return GetData(json).SingleOrDefault(g => g?.Name == name);
        }
    }
}
