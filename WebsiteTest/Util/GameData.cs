using System.Text.Json;
using WebsiteTest.Models;

namespace WebsiteTest.Util
{
    public static class GameData
    {
        public const string DataPath = "data";
        public const string GamePresentPath = "gamepresent";
        public const string GameDataJson = "games-data.json";

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static List<GameModel> GetData(IWebHostEnvironment env)
        {
            string filePath = Path.Combine(env.WebRootPath, "data", "gamepresent", "games-data.json");
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<GameModel>>(json, options) ?? [];
        }

        public static GameModel? GetModelByName(IWebHostEnvironment env, string name)
        {
            return GetData(env).SingleOrDefault(g => g?.Name == name);
        }
    }
}
