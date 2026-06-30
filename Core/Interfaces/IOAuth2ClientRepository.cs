using Core.Entities;

namespace Core.Interfaces
{
    public interface IOAuth2ClientRepository : IRepository<OAuth2ClientEntity, int>
    {
        Task<OAuth2ClientEntity?> GetByClientIdAsync(string clientId);
        Task<bool> ValidateClientSecretAsync(string clientId, string clientSecret);
    }
}

