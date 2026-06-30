using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Repositories
{
    public class OAuth2ClientRepository : BaseRepository<OAuth2ClientEntity, int>, IOAuth2ClientRepository
    {
        public OAuth2ClientRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<OAuth2ClientEntity?> GetByClientIdAsync(string clientId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.ClientId == clientId && !c.IsDeleted && c.IsActive);
        }

        public async Task<bool> ValidateClientSecretAsync(string clientId, string clientSecret)
        {
            var client = await GetByClientIdAsync(clientId);
            if (client == null)
                return false;

            // Hash the provided secret and compare with stored hash
            using var sha256 = SHA256.Create();
            var secretBytes = Encoding.UTF8.GetBytes(clientSecret);
            var hashBytes = sha256.ComputeHash(secretBytes);
            var hashString = Convert.ToBase64String(hashBytes);

            return hashString == client.ClientSecretHash;
        }
    }
}

