using Application.DTOs;
using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using AutoMapper;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.ActivityReport
{
    public class ActivityReportItemService : BaseService<ActivityReportItemEntity, ActivityReportItemDto, ActivityReportItemDto, int>, IActivityReportItemService
    {
        public ActivityReportItemService(
            IRepository<ActivityReportItemEntity, int> repository,
            IMapper mapper,
            ILogger<ActivityReportItemService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<ActivityReportItemDto>> GetByReportAsync(int operationReportId)
        {
            var items = await _repository.Query()
                .AsNoTracking()
                .Where(i => i.ActivityReportId == operationReportId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ActivityReportItemDto>>(items);
        }

    }
}
