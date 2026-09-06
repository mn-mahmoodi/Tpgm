using Application.DTOs;
using Application.Interfaces.OperationReport;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.OperationReport
{
    public class OperationVisitService : BaseService<OperationVisitEntity, OperationVisitDto, OperationVisitDto, int>, IOperationVisitService
    {
        public OperationVisitService(
            IRepository<OperationVisitEntity, int> repository,
            IMapper mapper,
            ILogger<OperationVisitService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<OperationVisitDto>> GetByReportItemAsync(int operationReportItemId)
        {
            var visits = await _repository.Query()
                .AsNoTracking()
                .Where(v => v.OperationReportItemId == operationReportItemId)
                .Include(v => v.VisitType)
                .OrderBy(v => v.Id)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OperationVisitDto>>(visits);
        }
    }
}
