using Application.DTOs;
using Application.DTOs.Asset;
using Application.DTOs.ActivityReport;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Interfaces;

namespace Application.Interfaces.ActivityReport
{
    public interface IActivityReportCommandService : IWriteService<ActivityReportEntity, ActivityReportCreateDto, ActivityReportCreateDto, ActivityReportDto, int>
    {
        Task<ActivityReportDto> ApproveAsync(int id, int approvedById, ActivityReportApproveDto approveDto);
        Task<ActivityReportDto> CreateWithItemsAsync(ActivityReportCreateDto dto);
        Task<ActivityReportDto> UpdateWithItemsAsync(int id, ActivityReportCreateDto dto);
    }
}
