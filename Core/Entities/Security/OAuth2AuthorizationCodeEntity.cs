

namespace Core.Entities
{
    public class OAuth2AuthorizationCodeEntity : BaseEntity<int>
    {
        public string Code { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string RedirectUri { get; set; } = string.Empty;
        public string Scopes { get; set; } = string.Empty;
        public string? CodeChallenge { get; set; }
        public string? CodeChallengeMethod { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public DateTime? UsedAt { get; set; }
    }
}
