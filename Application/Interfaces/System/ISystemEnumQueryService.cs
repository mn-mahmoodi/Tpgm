using Application.DTOs.Common;

namespace Application.Interfaces.System
{
    /// <summary>
    /// سرویس خواندن SystemEnum (درخت، تک‌رکورد، لیست تخت)
    /// </summary>
    public interface ISystemEnumQueryService
    {
        Task<List<SystemEnumTreeDto>> GetTreeAsync(int? parentId = null, bool includeInactive = false);
        Task<SystemEnumDetailDto?> GetByIdAsync(int id);
        Task<List<SystemEnumDetailDto>> GetFlatAsync(int? parentId = null, bool includeInactive = false);
    }
}