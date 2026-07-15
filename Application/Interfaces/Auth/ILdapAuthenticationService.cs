// Application/Interfaces/Auth/ILdapAuthenticationService.cs
namespace Application.Interfaces.Auth
{
    public interface ILdapAuthenticationService
    {
        Task<bool> ValidateCredentialsAsync(string username, string password);
    }
}