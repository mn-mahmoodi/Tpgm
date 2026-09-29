namespace Application.DTOs.Auth
{
    /// <summary>
    /// اطلاعات سبک کاربر برای لیست‌های انتخاب (نیروی انسانی و ...)
    /// </summary>
    public class UserLookupDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
