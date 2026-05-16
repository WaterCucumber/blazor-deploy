using System.Text.Json;

namespace Shared.Util
{
    public static class JsonOptions
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true
        };
    }
}
