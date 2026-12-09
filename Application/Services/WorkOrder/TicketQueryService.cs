using Application.DTOs.WorkOrder;
using Application.Interfaces.WorkOrder;
using AutoMapper;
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
    public class TicketQueryService : BaseReadService<TicketEntity, TicketListDto, TicketDto, int>, ITicketQueryService
    {
        public TicketQueryService(IRepository<TicketEntity, int> repo, IMapper mapper, ILogger<TicketQueryService> logger)
            : base(repo, mapper, logger) { }

        protected override IQueryable<TicketEntity> ApplyIncludesFromDto(IQueryable<TicketEntity> q, Type dtoType)
            => q.Include(t => t.Asset).Include(t => t.Catalog).Include(t => t.AssignedTo)
                .Include(t => t.OwnerOrgUnit).Include(t => t.WorkOrder);

        protected override IQueryable<TicketEntity> ApplyDefaultOrdering(IQueryable<TicketEntity> q)
            => q.OrderByDescending(t => t.CreateDate);

        protected override IQueryable<TicketEntity> ApplySearch(IQueryable<TicketEntity> q, string term)
            => q.Where(t => t.Title.Contains(term) || t.Description.Contains(term));
    }


}
