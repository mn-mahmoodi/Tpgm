using Application.DTOs.ActivityReport;
using Core.Entities.ActivityReport;
using Core.Specifications;

namespace Application.Interfaces.ActivityReport
{
    // ⭐ اینترفیس نوشتن (Create, Update, Delete)
    public interface IActivityReportAttributeCommandService
    {
        Task<ActivityReportAttributeDto> CreateAsync(CreateActivityReportAttributeDto dto);
        Task UpdateAsync(int id, CreateActivityReportAttributeDto dto);
        Task DeleteAsync(int id);
    }

    // ⭐ اینترفیس خواندن (Get, List)
    public interface IActivityReportAttributeQueryService
    {
        Task<List<ActivityReportAttributeDto>> GetByReportTypeAsync(int reportTypeId);
        Task<List<ActivityReportAttributeDto>> GetByFilterAsync(ReportRequirementType? requirementTypeId, List<int>? scopeIds, int? unitNumber, List<int>? reportTypeIds);
        Task<ActivityReportAttributeDto?> GetByIdAsync(int id);

        // ⭐ متدهای جدید برای GetAll و Query
        Task<IEnumerable<ActivityReportAttributeDto>> GetAllAsync();
        Task<PagedResult<ActivityReportAttributeDto>> QueryAsync(QueryParameters parameters);
    }
}