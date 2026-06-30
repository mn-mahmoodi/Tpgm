

namespace Core.Entities
{
    public class OAuth2RefreshTokenEntity : BaseEntity<int>
    {
        public string TokenHash { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string Scopes { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? Platform { get; set; }
        public string? Browser { get; set; }
        public string? DeviceType { get; set; }
        public DateTime? LastUsedAt { get; set; }
    }
}
