using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using WebsiteTest.Models;

namespace WebsiteTest.Pages
{
    public class IndexModel : PageModel
    {
        public List<GameModel> Games { get; set; } = [];
        private readonly IWebHostEnvironment _env;

        public IndexModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void OnGet()
        {
            JsonSerializerOptions options = new()
            {
                PropertyNameCaseInsensitive = true
            };

            string filePath = Path.Combine(_env.WebRootPath, "data", "gamepresent", "games-data.json");
            string json = System.IO.File.ReadAllText(filePath);
            Games = JsonSerializer.Deserialize<List<GameModel>>(json, options) ?? [];
        }
    }
}
