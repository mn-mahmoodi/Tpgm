using Application.DTOs.HSE;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.HSE
{
    /// <summary>
    /// سرویس خواندن رکوردهای HSE
    /// </summary>
    public interface IHSERecordQueryService : IReadService<HSERecordEntity, HSERecordListDto, HSERecordDto, int>
    {
        /// <summary>
        /// دریافت رکوردهای HSE بر اساس دارایی
        /// </summary>
        Task<IEnumerable<HSERecordDto>> GetByAssetAsync(int assetId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت رکوردهای HSE بر اساس واحد سازمانی
        /// </summary>
        Task<IEnumerable<HSERecordDto>> GetByOrganizationUnitAsync(int orgUnitId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت رکوردهای HSE در بازه زمانی
        /// </summary>
        Task<IEnumerable<HSERecordDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت رکوردهای HSE بر اساس نوع
        /// </summary>
        Task<IEnumerable<HSERecordDto>> GetByTypeAsync(short recordTypeCode, CancellationToken cancellationToken = default);

        /// <summary>
        /// جستجو در رکوردهای HSE
        /// </summary>
        Task<IEnumerable<HSERecordDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// سرویس نوشتن رکوردهای HSE
    /// </summary>
    public interface IHSERecordCommandService
    {
        /// <summary>
        /// ایجاد رکورد HSE جدید
        /// </summary>
        Task<HSERecordDto> CreateAsync(HSERecordCreateDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// بروزرسانی رکورد HSE
        /// </summary>
        Task<HSERecordDto> UpdateAsync(int id, HSERecordUpdateDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// حذف نرم رکورد HSE
        /// </summary>
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// تأیید رکورد HSE
        /// </summary>
        Task<HSERecordDto> ApproveAsync(int id, string? reviewerNote = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// رد رکورد HSE
        /// </summary>
        Task<HSERecordDto> RejectAsync(int id, string rejectionReason, CancellationToken cancellationToken = default);
    }
}
