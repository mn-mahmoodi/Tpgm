namespace Application.DTOs.Auth
{
    /// <summary>
    /// Represents an active user session (refresh token)
    /// </summary>
    public class SessionDto
    {
        public int Id { get; set; }
        public string ClientId { get; set; } = string.Empty;
        public string? ClientName { get; set; }
        public string Scopes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime? RevokedAt { get; set; }
        public bool IsCurrentSession { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? Platform { get; set; }
        public string? Browser { get; set; }
        public string? DeviceType { get; set; }
        public DateTime? LastUsedAt { get; set; }
    }

}

