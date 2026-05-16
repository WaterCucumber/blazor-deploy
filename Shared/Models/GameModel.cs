using Microsoft.Extensions.Hosting;
using Shared.Util;

namespace Shared.Models
{
    public class GameModel
    {
        private const int MAX_SCREENSHOTS = 10;

        public required string Name { get; set; }
        public required string ShortDescription { get; set; }
        public required string GameFile { get; set; }
        public required string Preview { get; set; }
        public required string[] Screenshots { get; set; } = [];
        private List<string>? CachedScreenshots { get; set; } = null;

        public void UpdateCache()
        {
            GetScreenshots(false);
        }

        public List<string> GetScreenshots(bool useCached = true)
        {
            List<string> output = [];

            if (useCached && CachedScreenshots != null)
            {
                Console.WriteLine("Using cache...");
                return CachedScreenshots;
            }

            if (Screenshots.Length > 0)
            {
                output = [.. Screenshots.Take(Math.Min(Screenshots.Length, MAX_SCREENSHOTS))];
            }

            CachedScreenshots = output;
            return output;
        }
    }
}