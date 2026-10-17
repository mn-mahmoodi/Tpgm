using Application.DTOs.Common;

namespace Application.Interfaces.System
{
    /// <summary>
    /// سرویس نوشتن SystemEnum (ایجاد با شناسه دستی، ویرایش، حذف)
    /// </summary>
    public interface ISystemEnumCommandService
    {
        Task<SystemEnumDetailDto> CreateAsync(CreateSystemEnumDto dto);
        Task<SystemEnumDetailDto> UpdateAsync(int id, UpdateSystemEnumDto dto);
        Task DeleteAsync(int id);
    }
}