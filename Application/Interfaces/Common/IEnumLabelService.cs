using Application.DTOs.Common;
using Core.Entities;

namespace Application.Interfaces.Common
{
    /// <summary>
    /// سرویس مدیریت برچسب‌های Enum
    /// </summary>
    public interface IEnumLabelService
    {
        /// <summary>
        /// دریافت برچسب فارسی یک مقدار Enum
        /// </summary>
        Task<string> GetLabelAsync(string enumTypeName, short code, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت تمام مقادیر یک Enum با برچسب‌های فارسی
        /// </summary>
        Task<IEnumerable<EnumItemDto>> GetEnumValuesAsync(string enumTypeName, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت برچسب‌های چند Enum به‌صورت دسته‌ای
        /// </summary>
        Task<IDictionary<string, IEnumerable<EnumItemDto>>> GetMultipleEnumsAsync(IEnumerable<string> enumTypeNames, CancellationToken cancellationToken = default);

        /// <summary>
        /// بررسی وجود یک نوع Enum
        /// </summary>
        Task<bool> EnumExistsAsync(string enumTypeName, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت لیست تمام Enum‌های سیستم
        /// </summary>
        Task<IEnumerable<string>> GetAllEnumTypesAsync(CancellationToken cancellationToken = default);
    }
}
