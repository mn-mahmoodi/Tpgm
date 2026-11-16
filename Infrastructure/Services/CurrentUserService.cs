using Application.Interfaces.Common;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        // ⭐ نام هدری که فرانت‌اند برای ارسال واحد سازمانی انتخاب شده استفاده می‌کند
        private const string SelectedOrgUnitHeaderName = "X-Selected-Org-Unit";

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int UserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(value, out var id) ? id : 0;
            }
        }

        public string? Username => _httpContextAccessor.HttpContext?.User?.Identity?.Name;

        public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public List<string>? Permissions =>
            _httpContextAccessor.HttpContext?.User?.FindAll("Claim")
                .Select(c => c.Value)
                .ToList();

        public bool IsAdmin => _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") ?? false;

        public int? PrimaryOrgUnitId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User?.FindFirst("PrimaryOrgUnitId")?.Value;
                return int.TryParse(value, out var id) ? id : null;
            }
        }

        public int? SelectedOrgUnitId
        {
            get
            {
                // ۱. تلاش برای خواندن از هدر (زمانی که کاربر واحد خود را تغییر داده است)
                var headerValue = _httpContextAccessor.HttpContext?.Request.Headers[SelectedOrgUnitHeaderName].FirstOrDefault();

                if (int.TryParse(headerValue, out var selectedId) && selectedId > 0)
                {
                    // (اختیاری) در اینجا می‌توانید بررسی کنید که آیا کاربر واقعاً عضو این واحد است یا خیر.
                    // اما چون CurrentUserService در لایه Infrastructure است و دسترسی به دیتابیس ندارد،
                    // این اعتبارسنجی بهتر است در میدل‌ور یا در سرویس‌ها انجام شود.
                    return selectedId;
                }

                // ۲. اگر هدر ارسال نشده بود یا نامعتبر بود، واحد اصلی را برگردان
                return PrimaryOrgUnitId;
            }
        }

    }
}
