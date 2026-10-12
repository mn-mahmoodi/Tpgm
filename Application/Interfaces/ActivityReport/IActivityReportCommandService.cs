using Application.DTOs;
using Application.DTOs.Asset;
using Application.DTOs.ActivityReport;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Interfaces;

namespace Application.Interfaces.ActivityReport
{
    public interface IActivityReportCommandService : IWriteService<ActivityReportEntity, CreateActivityReportDto, UpdateActivityReportDto, ActivityReportDto, int>
    {
        Task<ActivityReportDto> ApproveAsync(int id, int approvedById, ActivityReportApproveDto approveDto);
        Task<ActivityReportDto> CreateWithItemsAsync(CreateActivityReportDto dto);
        Task<ActivityReportDto> UpdateWithItemsAsync(int id, UpdateActivityReportDto dto);
    }
}
