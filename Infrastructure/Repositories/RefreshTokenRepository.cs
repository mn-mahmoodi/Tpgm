using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;
        public RefreshTokenRepository(AppDbContext context) => _context = context;

        public IQueryable<OAuth2RefreshTokenEntity> Query() => _context.OAuth2RefreshTokens.AsQueryable();

        public async Task<OAuth2RefreshTokenEntity?> GetByTokenHashAsync(string tokenHash)
        {
            return await _context.OAuth2RefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
        }

        public async Task AddAsync(OAuth2RefreshTokenEntity refreshToken)
        {
            await _context.OAuth2RefreshTokens.AddAsync(refreshToken);
        }

        public void Update(OAuth2RefreshTokenEntity refreshToken)
        {
            _context.OAuth2RefreshTokens.Update(refreshToken);
        }

        public async Task<IEnumerable<OAuth2RefreshTokenEntity>> GetUserRefreshTokensAsync(int userId, string? clientId = null)
        {
            var query = _context.OAuth2RefreshTokens.Where(t => t.UserId == userId && !t.IsRevoked);
            if (!string.IsNullOrEmpty(clientId))
                query = query.Where(t => t.ClientId == clientId);
            return await query.ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}