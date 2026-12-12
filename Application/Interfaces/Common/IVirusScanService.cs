using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Common
{
    /// <summary>
    /// سرویس اسکن ویروس فایل‌های آپلود شده
    /// </summary>
    public interface IVirusScanService
    {
        /// <summary>
        /// اسکن یک فایل برای شناسایی ویروس
        /// </summary>
        /// <param name="file">فایل ورودی</param>
        /// <param name="cancellationToken">توکن لغو</param>
        /// <returns>true اگر فایل سالم باشد، false اگر آلوده باشد</returns>
        Task<bool> ScanFileAsync(IFormFile file, CancellationToken cancellationToken = default);

        /// <summary>
        /// اسکن یک فایل از مسیر فایل سیستم
        /// </summary>
        /// <param name="filePath">مسیر فایل</param>
        /// <param name="cancellationToken">توکن لغو</param>
        /// <returns>true اگر فایل سالم باشد، false اگر آلوده باشد</returns>
        Task<bool> ScanFileAsync(string filePath, CancellationToken cancellationToken = default);

        /// <summary>
        /// اسکن محتوای باینری یک فایل
        /// </summary>
        /// <param name="fileContent">محتوای فایل</param>
        /// <param name="fileName">نام فایل</param>
        /// <param name="cancellationToken">توکن لغو</param>
        /// <returns>true اگر محتوا سالم باشد، false اگر آلوده باشد</returns>
        Task<bool> ScanContentAsync(byte[] fileContent, string fileName, CancellationToken cancellationToken = default);

        /// <summary>
        /// بررسی اینکه سرویس اسکن ویروس فعال و در دسترس است
        /// </summary>
        Task<bool> IsAvailableAsync();
    }
}
