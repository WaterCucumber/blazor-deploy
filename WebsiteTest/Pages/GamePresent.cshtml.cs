using Microsoft.AspNetCore.Mvc.RazorPages;
using WebsiteTest.Models;
using WebsiteTest.Util;

namespace WebsiteTest.Pages
{
    public class GamePresentModel : PageModel
    {
        public GameModel Game { get; set; }
        private readonly IWebHostEnvironment _env;

        public GamePresentModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void OnGet(string? gameName)
        {
            if (gameName == null)
            {
                BadRequest($"Parameter 'gameName' is requested");
                return;
            }

            var result = GameData.GetModelByName(_env, gameName);

            if (result == null)
            {
                BadRequest($"Unknown game name '{gameName}'");
                Game = new() { Name = "", GameFile = "", Preview = "", Screenshots = [], ShortDescription = "" };
                return;
            }

            Game = result;
        }
    }
}
