using System.Text.RegularExpressions;

namespace Core.Helpers
{
    /// <summary>
    /// Utility class for parsing User-Agent strings to extract platform, browser, and device information
    /// </summary>
    public static class UserAgentParser
    {
        /// <summary>
        /// Parses user agent string to extract platform information
        /// </summary>
        public static string? GetPlatform(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
                return null;

            var ua = userAgent.ToLower();

            if (ua.Contains("windows"))
                return "Windows";
            if (ua.Contains("mac os") || ua.Contains("macos"))
                return "macOS";
            if (ua.Contains("linux") && !ua.Contains("android"))
                return "Linux";
            if (ua.Contains("android"))
                return "Android";
            if (ua.Contains("iphone") || ua.Contains("ipad") || ua.Contains("ios"))
                return "iOS";
            if (ua.Contains("xbox"))
                return "Xbox";
            if (ua.Contains("playstation"))
                return "PlayStation";

            return "Unknown";
        }

        /// <summary>
        /// Parses user agent string to extract browser/client information
        /// </summary>
        public static string? GetBrowser(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
                return null;

            var ua = userAgent.ToLower();

            // Check for mobile apps first
            if (ua.Contains("okhttp") || ua.Contains("android"))
                return "Android App";
            if (ua.Contains("cfnetwork") || ua.Contains("darwin"))
                return "iOS App";

            // Check for browsers
            if (ua.Contains("edg/") || ua.Contains("edgios/") || ua.Contains("edga/"))
                return "Edge";
            if (ua.Contains("chrome/") && !ua.Contains("edg"))
                return "Chrome";
            if (ua.Contains("firefox/"))
                return "Firefox";
            if (ua.Contains("safari/") && !ua.Contains("chrome"))
                return "Safari";
            if (ua.Contains("opera/") || ua.Contains("opr/"))
                return "Opera";
            if (ua.Contains("msie") || ua.Contains("trident/"))
                return "Internet Explorer";
            if (ua.Contains("postman"))
                return "Postman";
            if (ua.Contains("insomnia"))
                return "Insomnia";
            if (ua.Contains("curl"))
                return "cURL";

            return "Unknown";
        }

        /// <summary>
        /// Parses user agent string to extract device type
        /// </summary>
        public static string? GetDeviceType(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
                return null;

            var ua = userAgent.ToLower();

            if (ua.Contains("mobile") || ua.Contains("android") || ua.Contains("iphone"))
                return "Mobile";
            if (ua.Contains("tablet") || ua.Contains("ipad"))
                return "Tablet";
            if (ua.Contains("tv") || ua.Contains("smart-tv"))
                return "TV";
            if (ua.Contains("watch"))
                return "Watch";

            return "Desktop";
        }

    }
}

