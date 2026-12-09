using Application.DTOs.WorkOrder;
using Application.Interfaces.WorkOrder;
using AutoMapper;
using Core.Entities;
using Core.Entities.WorkOrder;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.WorkOrder
{
    public class WorkOrderQueryService : BaseReadService<WorkOrderEntity, WorkOrderListDto, WorkOrderDto, int>, IWorkOrderQueryService
    {
        public WorkOrderQueryService(IRepository<WorkOrderEntity, int> repo, IMapper mapper, ILogger<WorkOrderQueryService> logger)
            : base(repo, mapper, logger) { }

        protected override IQueryable<WorkOrderEntity> ApplyIncludesFromDto(IQueryable<WorkOrderEntity> q, Type dtoType)
            => q.Include(w => w.Asset).Include(w => w.Supervisor).Include(w => w.OwnerOrgUnit);

        protected override IQueryable<WorkOrderEntity> ApplyDefaultOrdering(IQueryable<WorkOrderEntity> q)
            => q.OrderByDescending(w => w.CreateDate);

        protected override IQueryable<WorkOrderEntity> ApplySearch(IQueryable<WorkOrderEntity> q, string term)
            => q.Where(w => w.WorkOrderNumber.Contains(term) || w.Title.Contains(term));

        public override async Task<WorkOrderDto?> GetByIdAsync(int id)
        {
            var e = await _repository.Query().AsNoTracking().AsSplitQuery()
                .Include(w => w.Asset).Include(w => w.Catalog).Include(w => w.Supervisor)
                .Include(w => w.OwnerOrgUnit).Include(w => w.SourceTickets).Include(w => w.Tasks)
                .Include(w => w.PartUsages).ThenInclude(p => p.Catalog)
                .Include(w => w.PersonnelUsages).ThenInclude(p => p.User)
                .FirstOrDefaultAsync(w => w.Id == id);
            return e == null ? null : _mapper.Map<WorkOrderDto>(e);
        }
    }


}
