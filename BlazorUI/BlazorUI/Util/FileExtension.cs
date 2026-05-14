namespace BlazorUI.Util
{
    public static class FileExtension
    {
        private static readonly string[] VideoExtensions = { ".mp4", ".avi", ".mkv", ".mov" };
        private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".gif" };

        public static bool IsImage(string file) => IsFileType(file, ImageExtensions);
        public static bool IsVideo(string file) => IsFileType(file, VideoExtensions);

        public static bool IsFileType(string file, string[] type)
        {
            return type.Any(i => i == Path.GetExtension(file));
        }
    }
}
