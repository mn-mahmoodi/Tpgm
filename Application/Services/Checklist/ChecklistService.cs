using Application.DTOs.ActivityReport;
using Application.DTOs.Checklist;
using Application.Interfaces.ActivityReport;
using Application.Services.ActivityReport;
using AutoMapper;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Checklist
{
    public interface IChecklistService : IService<MaintenanceChecklistEntity, ChecklistDto, ChecklistDto, int>
    {
        // دریافت چک‌لیست‌های تخصیص‌یافته به یک فیلد گزارش
        Task<List<ChecklistDto>> GetItemsByAttributeIdAsync(int activityReportAttributeId);
    }

    public class ChecklistService : BaseService<MaintenanceChecklistEntity, ChecklistDto, ChecklistDto, int>, IChecklistService
    {
        private readonly IRepository<MaintenanceChecklistAssignmentEntity, int> _assignmentRepo;
        private readonly IMapper _mapper;

        public ChecklistService(
            IRepository<MaintenanceChecklistEntity, int> repository,
            IRepository<MaintenanceChecklistAssignmentEntity, int> assignmentRepo,
            IMapper mapper,
            ILogger<ChecklistService> logger)
            : base(repository, mapper, logger)
        {
            _assignmentRepo = assignmentRepo;
            _mapper = mapper;
        }

        public async Task<List<ChecklistDto>> GetItemsByAttributeIdAsync(int activityReportAttributeId)
        {
            // واکشی سوالاتی که به این فیلد پویای گزارش متصل شده‌اند
            var assignments = await _assignmentRepo.Query()
                .Include(a => a.MaintenanceChecklist)
                .Where(a => a.ActivityReportAttributeId == activityReportAttributeId && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();

            return _mapper.Map<List<ChecklistDto>>(
                assignments.Select(a => a.MaintenanceChecklist).ToList()
            );
        }
    }
}