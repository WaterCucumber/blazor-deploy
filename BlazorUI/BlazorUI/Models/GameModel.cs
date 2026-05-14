using BlazorUI.Util;

namespace BlazorUI.Models
{
    public class GameModel
    {
        public required string Name { get; set; }
        public required string ShortDescription { get; set; }
        public required string GameFile { get; set; }
        public required string Preview { get; set; }
        public string[] Screenshots { get; set; } = [];
        public string ScreenshotsFolder { get; set; } = "";

        public List<string> GetScreenshots()
        {
            List<string> output = [];

            if(Screenshots.Length > 0)
            {
                output = [.. Screenshots];
            }
            else
            {
                if(Directory.Exists(ScreenshotsFolder))
                {
                    var files = Directory.EnumerateFiles(ScreenshotsFolder);
                    foreach (string file in files)
                    {
                        if (FileExtension.IsImage(file))
                        {
                            output.Add(file);
                        }
                    }
                }
            }

            return output;
        }
    }
}
