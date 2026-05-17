using Microsoft.Extensions.Hosting;
using Shared.Util;

namespace Shared.Models
{
    public class GameModel
    {
        public required string Name { get; set; }
        public required string ShortDescription { get; set; }
        public required string GameFile { get; set; }
        public required string[] Previews { get; set; }
        public required string[] Screenshots { get; set; } = [];

        public string[] GetImgs()
        {
            var result = Previews.ToList();
            return [.. result.Union(Screenshots)];
        }
    }
}