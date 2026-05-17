namespace Shared.Util
{
    public static class Paths
    {
        public static class Absolute
        {
            public static readonly string WWWRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot");
            public static readonly string Data = Path.Combine(WWWRoot, "data");
            public static readonly string GamePresent = Path.Combine(Data, "gamepresent");
            public static readonly string Screenshots = Path.Combine(GamePresent, "screenshots");
            public static readonly string Cats = Path.Combine(Screenshots, "cats");
        }
        
        public const string Data = "/data";

        public const string Icons = Data + "/icons";
        public const string GamePresent = Data + "/gamepresent";

        public const string Screenshots = GamePresent + "/screenshots";
        public const string GameRars = GamePresent + "/games";
        public const string GameDataJson = GamePresent + "/games-data.json";
    }
}
