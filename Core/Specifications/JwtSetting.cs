using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specifications
{
    public class JwtSettings
    {
        public string Secret { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpirationMinutes { get; set; }
        
        /// <summary>
        /// Optional encryption key for JWT token encryption (JWE).
        /// If not provided, tokens will only be signed (JWS) without encryption.
        /// </summary>
        public string? EncryptKey { get; set; }
    }
}
