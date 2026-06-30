

namespace Core.Entities
{
    public class OAuth2ClientEntity : BaseEntity<int>
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecretHash { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string RedirectUris { get; set; } = string.Empty;
        public string AllowedGrantTypes { get; set; } = "authorization_code,refresh_token";
        public string AllowedScopes { get; set; } = "read,write";
        public bool RequirePkce { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public int? AccessTokenLifetimeMinutes { get; set; }
        public int? RefreshTokenLifetimeDays { get; set; }
    }
}
