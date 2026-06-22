namespace MedicostReact.Server.Helpers
{
    public static class MapHelper
    {
        public static string? ConvertToEmbedMapUrl(string? originalUrl)
        {
            if (string.IsNullOrWhiteSpace(originalUrl))
                return null;

            // ✅ Already embed URL hai
            if (originalUrl.Contains("google.com/maps/embed"))
                return originalUrl;

            // ✅ Share URL ko embed URL mein convert karo
            // e.g. https://maps.google.com/?q=... 
            //   => https://www.google.com/maps/embed?pb=...
            // Short URL case — as-is return karo
            // (Full conversion API key maangti hai)
            if (originalUrl.Contains("maps.app.goo.gl") ||
                originalUrl.Contains("goo.gl/maps"))
            {
                // Short URLs ko embed nahi kar sakte directly
                // Frontend ko raw URL pass karo
                return originalUrl;
            }

            // ✅ Regular maps URL ko embed mein convert karo
            if (originalUrl.Contains("google.com/maps"))
            {
                // Place URL format handle karo
                var embedUrl = originalUrl
                    .Replace("/maps/place", "/maps/embed?pb=")
                    .Replace("/maps?", "/maps/embed?");

                return embedUrl;
            }

            return originalUrl;
        }
    }
}