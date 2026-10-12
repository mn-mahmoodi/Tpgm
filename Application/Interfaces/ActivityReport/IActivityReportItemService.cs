using Application.DTOs;
using Application.DTOs.ActivityReport;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Interfaces;

namespace Application.Interfaces.ActivityReport
{
    public interface IActivityReportItemService : IService<ActivityReportItemEntity, ActivityReportItemDto, ActivityReportItemDto, int>
    {
        Task<IEnumerable<ActivityReportItemDto>> GetByReportAsync(int operationReportId);
        Task<IEnumerable<ActivityReportItemDto>> GetByUnitAsync(int unitNumber);
    }
}
