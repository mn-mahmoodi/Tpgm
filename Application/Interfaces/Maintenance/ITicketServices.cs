using Application.DTOs.WorkOrder;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;

namespace Application.Interfaces.WorkOrder
{
    /// <summary>
    /// سرویس خواندن تیکت‌ها
    /// </summary>
    public interface ITicketQueryService : IReadService<TicketEntity, TicketListDto, TicketDto, int>
    {
        /// <summary>
        /// دریافت تیکت‌های مرتبط با دارایی
        /// </summary>
        Task<IEnumerable<TicketDto>> GetByAssetAsync(int assetId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت تیکت‌های با وضعیت خاص
        /// </summary>
        Task<IEnumerable<TicketDto>> GetByStatusAsync(short statusCode, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت تیکت‌های باز
        /// </summary>
        Task<IEnumerable<TicketDto>> GetOpenTicketsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت تیکت‌های با اولویت بالا و بحرانی
        /// </summary>
        Task<IEnumerable<TicketDto>> GetHighPriorityAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت تیکت‌های با اولویت مشخص
        /// </summary>
        Task<IEnumerable<TicketDto>> GetByPriorityAsync(TicketPriority priority, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت تیکت‌های محول شده به کاربر جاری
        /// </summary>
        Task<IEnumerable<TicketDto>> GetMyAssignedTicketsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت تیکت‌های ایجاد شده توسط کاربر جاری
        /// </summary>
        Task<IEnumerable<TicketDto>> GetMyCreatedTicketsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// جستجوی تیکت‌ها
        /// </summary>
        Task<IEnumerable<TicketDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// سرویس نوشتن تیکت‌ها
    /// </summary>
    public interface ITicketCommandService
    {
        /// <summary>
        /// ایجاد تیکت جدید
        /// </summary>
        Task<TicketDto> CreateAsync(TicketCreateDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// بروزرسانی تیکت
        /// </summary>
        Task<TicketDto> UpdateAsync(int id, TicketUpdateDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// واگذاری تیکت به کاربر
        /// </summary>
        Task<TicketDto> AssignAsync(int id, int userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// بروزرسانی وضعیت تیکت
        /// </summary>
        Task<TicketDto> UpdateStatusAsync(int id, short statusCode, string? note = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// بروزرسانی اولویت تیکت
        /// </summary>
        Task<TicketDto> UpdatePriorityAsync(int id, TicketPriority priority, string? reason = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// بستن تیکت
        /// </summary>
        Task<TicketDto> CloseAsync(int id, string? closureNote = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// حذف نرم تیکت
        /// </summary>
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// حذف نرم تیکت (نام جایگزین برای سازگاری)
        /// </summary>
        Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
