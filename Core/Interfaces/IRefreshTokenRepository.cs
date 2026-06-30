using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IRefreshTokenRepository
    {
        IQueryable<OAuth2RefreshTokenEntity> Query();

        Task<OAuth2RefreshTokenEntity?> GetByTokenHashAsync(string tokenHash);
        Task AddAsync(OAuth2RefreshTokenEntity refreshToken);
        void Update(OAuth2RefreshTokenEntity refreshToken);
        Task<IEnumerable<OAuth2RefreshTokenEntity>> GetUserRefreshTokensAsync(int userId, string? clientId = null);
        Task SaveChangesAsync();
    }
}