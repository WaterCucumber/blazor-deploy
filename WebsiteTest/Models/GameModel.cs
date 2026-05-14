namespace WebsiteTest.Models
{
    public class GameModel
    {
        public required string Name { get; set; }
        public required string ShortDescription { get; set; }
        public required string GameFile { get; set; }
        public required string Preview { get; set; }
        public required string[] Screenshots { get; set; }
    }
}
