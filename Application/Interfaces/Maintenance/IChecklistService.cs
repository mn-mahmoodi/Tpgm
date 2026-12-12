using Application.DTOs.Checklist;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Maintenance
{
    /// <summary>
    /// سرویس مدیریت چک‌لیست‌های نگهداری
    /// </summary>
    public interface IChecklistService : IService<MaintenanceChecklistEntity, ChecklistDto, ChecklistListDto, int>
    {
        /// <summary>
        /// دریافت چک‌لیست‌های فعال
        /// </summary>
        Task<IEnumerable<ChecklistDto>> GetActiveChecklistsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت چک‌لیست‌های مرتبط با یک فعالیت نگهداری
        /// </summary>
        Task<IEnumerable<ChecklistDto>> GetByMaintenanceActivityAsync(int activityId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت آیتم‌های یک چک‌لیست
        /// </summary>
        Task<IEnumerable<ChecklistItemDto>> GetChecklistItemsAsync(int checklistId, CancellationToken cancellationToken = default);

        /// <summary>
        /// ایجاد آیتم چک‌لیست
        /// </summary>
        Task<ChecklistItemDto> CreateItemAsync(int checklistId, ChecklistItemCreateDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// بروزرسانی آیتم چک‌لیست
        /// </summary>
        Task UpdateItemAsync(int itemId, ChecklistItemUpdateDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// حذف آیتم چک‌لیست
        /// </summary>
        Task DeleteItemAsync(int itemId, CancellationToken cancellationToken = default);

        /// <summary>
        /// تغییر ترتیب نمایش آیتم‌های چک‌لیست
        /// </summary>
        Task ReorderItemsAsync(int checklistId, Dictionary<int, int> itemOrderMap, CancellationToken cancellationToken = default);

        /// <summary>
        /// کپی کردن یک چک‌لیست
        /// </summary>
        Task<ChecklistDto> DuplicateAsync(int checklistId, string newTitle, CancellationToken cancellationToken = default);
    }
}
