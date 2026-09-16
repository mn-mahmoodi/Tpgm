using System.Security.Cryptography;
using System.Text;
using Application.Interfaces.Common;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.Services
{
    public class CaptchaService : ICaptchaService
    {
        private readonly IMemoryCache _cache;
        private const int CodeLength = 5;
        private const int ExpiryMinutes = 3;

        private static readonly string[] FontFamilies = ["Arial", "Verdana", "Tahoma", "Courier New"];
        private static readonly string[] NoiseColors = ["#666", "#888", "#999", "#aaa", "#bbb"];

        public CaptchaService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public (string captchaId, string imageBase64) GenerateCaptcha()
        {
            var code = GenerateCode();
            var captchaId = Guid.NewGuid().ToString("N");
            _cache.Set($"captcha_{captchaId}", code, TimeSpan.FromMinutes(ExpiryMinutes));

            var svg = GenerateSvg(code);
            var base64 = $"data:image/svg+xml;base64,{Convert.ToBase64String(Encoding.UTF8.GetBytes(svg))}";

            return (captchaId, base64);
        }

        public bool ValidateCaptcha(string captchaId, string code)
        {
            if (string.IsNullOrEmpty(captchaId) || string.IsNullOrEmpty(code))
                return false;

            var key = $"captcha_{captchaId}";
            if (_cache.TryGetValue<string>(key, out var cachedCode))
            {
                _cache.Remove(key);
                return string.Equals(cachedCode, code, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        private static string GenerateCode()
        {
            var sb = new StringBuilder(CodeLength);
            for (int i = 0; i < CodeLength; i++)
            {
                sb.Append(RandomNumberGenerator.GetInt32(0, 10));
            }
            return sb.ToString();
        }

        private static string GenerateSvg(string code)
        {
            var random = new Random();
            int width = 160;
            int height = 55;

            var sb = new StringBuilder();
            sb.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"{height}\" viewBox=\"0 0 {width} {height}\">");

            // Background
            sb.AppendLine($"<rect width=\"{width}\" height=\"{height}\" fill=\"#f0f0f0\" rx=\"6\"/>");

            // Noise lines
            for (int i = 0; i < 6; i++)
            {
                int x1 = random.Next(0, width);
                int y1 = random.Next(0, height);
                int x2 = random.Next(0, width);
                int y2 = random.Next(0, height);
                string color = NoiseColors[random.Next(NoiseColors.Length)];
                sb.AppendLine($"<line x1=\"{x1}\" y1=\"{y1}\" x2=\"{x2}\" y2=\"{y2}\" stroke=\"{color}\" stroke-width=\"1\" opacity=\"0.6\"/>");
            }

            // Noise dots
            for (int i = 0; i < 30; i++)
            {
                int cx = random.Next(0, width);
                int cy = random.Next(0, height);
                string color = NoiseColors[random.Next(NoiseColors.Length)];
                sb.AppendLine($"<circle cx=\"{cx}\" cy=\"{cy}\" r=\"1.5\" fill=\"{color}\" opacity=\"0.5\"/>");
            }

            // Digits
            var colors = new[] { "#1a1a2e", "#16213e", "#0f3460", "#2c3e50", "#34495e" };
            for (int i = 0; i < code.Length; i++)
            {
                int x = 15 + i * 28 + random.Next(-4, 5);
                int y = 35 + random.Next(-5, 6);
                int rotate = random.Next(-15, 16);
                string color = colors[random.Next(colors.Length)];
                string font = FontFamilies[random.Next(FontFamilies.Length)];
                int fontSize = random.Next(22, 28);
                sb.AppendLine($"<text x=\"{x}\" y=\"{y}\" font-family=\"{font}\" font-size=\"{fontSize}\" font-weight=\"bold\" fill=\"{color}\" transform=\"rotate({rotate} {x} {y})\">{code[i]}</text>");
            }

            sb.AppendLine("</svg>");
            return sb.ToString();
        }
    }
}
