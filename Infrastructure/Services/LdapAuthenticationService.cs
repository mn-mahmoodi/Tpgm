// Infrastructure/Services/LdapAuthenticationService.cs
using Application.Interfaces.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.DirectoryServices.AccountManagement;

namespace Infrastructure.Services
{
    public class LdapAuthenticationService : ILdapAuthenticationService
    {
        private readonly LdapSettings _ldapSettings;

        public LdapAuthenticationService(IOptions<LdapSettings> ldapSettings)
        {
            _ldapSettings = ldapSettings.Value;
        }

        public async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            if (!_ldapSettings.Enabled || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            try
            {
                // استفاده از PrincipalContext برای احراز هویت Active Directory
                
                using var context = new PrincipalContext(
                    ContextType.Domain,
                    _ldapSettings.Domain,
                    _ldapSettings.BaseDN,
                    ContextOptions.Negotiate | ContextOptions.Signing | ContextOptions.Sealing
                );

                // اعتبارسنجی نام کاربری و رمز عبور
                var isValid = context.ValidateCredentials(username, password);//, ContextOptions.SimpleBind);
                return await Task.FromResult(isValid);
            }
            catch (Exception ex)
            {
                // لاگ خطا (در صورت وجود)
                // _logger.LogError(ex, "LDAP authentication failed for user: {Username}", username);
                return false;
            }
        }
    }

    public class LdapSettings
    {
        public bool Enabled { get; set; }
        public string Domain { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string BaseDN { get; set; } = string.Empty;
    }
}