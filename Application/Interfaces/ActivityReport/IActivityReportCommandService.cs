using Application.DTOs;
using Application.DTOs.Asset;
using Application.DTOs.ActivityReport;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Interfaces;

namespace Application.Interfaces.ActivityReport
{
    public interface IActivityReportCommandService : IWriteService<ActivityReportEntity, ModifyActivityReportDto, ModifyActivityReportDto, ActivityReportDto, int>
    {
        Task<ActivityReportDto> ApproveAsync(int id, int approvedById, ActivityReportApproveDto approveDto);
        Task<ActivityReportDto> CreateWithItemsAsync(ModifyActivityReportDto dto);
        Task<ActivityReportDto> UpdateWithItemsAsync(int id, ModifyActivityReportDto dto);
    }
}
