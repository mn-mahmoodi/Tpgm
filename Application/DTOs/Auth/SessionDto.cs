namespace Application.DTOs.Auth
{
    /// <summary>
    /// Represents an active user session (refresh token)
    /// </summary>
    public class SessionDto
    {
        /// <summary>
        /// Session ID (refresh token ID)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Client ID that owns this session
        /// </summary>
        public string ClientId { get; set; } = string.Empty;

        /// <summary>
        /// Client name (if available)
        /// </summary>
        public string? ClientName { get; set; }

        /// <summary>
        /// Scopes associated with this session
        /// </summary>
        public string Scopes { get; set; } = string.Empty;

        /// <summary>
        /// When the session was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the session expires
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Whether the session is revoked
        /// </summary>
        public bool IsRevoked { get; set; }

        /// <summary>
        /// When the session was revoked (if revoked)
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// Whether this is the current session (based on the refresh token provided)
        /// </summary>
        public bool IsCurrentSession { get; set; }

        /// <summary>
        /// IP address from which the session was created
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// User-Agent string from the request
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// Platform/Device type (e.g., "Windows", "iOS", "Android", "Web")
        /// </summary>
        public string? Platform { get; set; }

        /// <summary>
        /// Browser/Client name (e.g., "Chrome", "Firefox", "Mobile App")
        /// </summary>
        public string? Browser { get; set; }

        /// <summary>
        /// Device information (e.g., "Desktop", "Mobile", "Tablet")
        /// </summary>
        public string? DeviceType { get; set; }

        /// <summary>
        /// Last time the session was used (for refresh operations)
        /// </summary>
        public DateTime? LastUsedAt { get; set; }
    }
}

