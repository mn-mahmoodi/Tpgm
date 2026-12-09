using Application.DTOs.WorkOrder;
using Application.Interfaces.WorkOrder;
using AutoMapper;
using Core.Entities;
using Core.Entities.WorkOrder;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.WorkOrder
{
    public class WorkOrderCommandService : BaseWriteService<WorkOrderEntity, WorkOrderCreateDto, WorkOrderUpdateDto, WorkOrderDto, int>, IWorkOrderCommandService
    {
        private readonly IRepository<TicketEntity, int> _tickets;
        private readonly IRepository<WorkOrderTaskEntity, int> _tasks;
        private readonly IUnitOfWork _uow;

        public WorkOrderCommandService(
            IRepository<WorkOrderEntity, int> repo,
            IRepository<TicketEntity, int> tickets,
            IRepository<WorkOrderTaskEntity, int> tasks,
            IUnitOfWork uow, IMapper mapper, ILogger<WorkOrderCommandService> logger)
            : base(repo, mapper, logger) { _tickets = tickets; _tasks = tasks; _uow = uow; }

        private async Task<string> NextNumberAsync()
        {
            var prefix = $"WO-{DateTime.UtcNow.Year}-";
            var last = await _repository.QueryWithDeleted()
                .Where(w => w.WorkOrderNumber.StartsWith(prefix))
                .OrderByDescending(w => w.WorkOrderNumber)
                .Select(w => w.WorkOrderNumber).FirstOrDefaultAsync();
            var seq = last != null && int.TryParse(last[prefix.Length..], out var n) ? n + 1 : 1;
            return $"{prefix}{seq:D5}";
        }

        public override async Task<WorkOrderDto> CreateAsync(WorkOrderCreateDto dto)
        {
            await _uow.BeginTransactionAsync();
            try
            {
                var entity = _mapper.Map<WorkOrderEntity>(dto);
                entity.WorkOrderNumber = await NextNumberAsync();
                await _repository.AddAsync(entity);
                await _uow.SaveChangesAsync();

                if (dto.SourceTicketIds.Count > 0)
                {
                    var tickets = await _tickets.Query()
                        .Where(t => dto.SourceTicketIds.Contains(t.Id)).ToListAsync();
                    if (tickets.Count != dto.SourceTicketIds.Distinct().Count())
                        throw new BadRequestException("برخی تیکت‌ها یافت نشدند");
                    if (tickets.Any(t => t.WorkOrderId != null))
                        throw new BadRequestException("برخی تیکت‌ها قبلاً به دستور کار تبدیل شده‌اند");
                    foreach (var t in tickets) { t.WorkOrderId = entity.Id; t.Status = TicketStatus.InProgress; }
                }
                await _uow.CommitTransactionAsync();
                return _mapper.Map<WorkOrderDto>(entity);
            }
            catch { await _uow.RollbackTransactionAsync(); throw; }
        }

        public override async Task UpdateAsync(int id, WorkOrderUpdateDto dto)
        {
            var entity = await _repository.GetByIdAsync(id) ?? throw new NotFoundException($"دستور کار {id} یافت نشد");
            if (entity.Status is WorkOrderStatus.Completed or WorkOrderStatus.Cancelled)
                throw new BadRequestException("دستور کار پایان‌یافته قابل ویرایش نیست");
            if (dto.Status == WorkOrderStatus.Completed)
                throw new BadRequestException("برای تکمیل از endpoint مخصوص complete استفاده کنید");
            var old = entity.Status;
            _mapper.Map(dto, entity);
            if (old == WorkOrderStatus.Planned && entity.Status == WorkOrderStatus.InProgress)
                entity.ActualStart ??= DateTime.UtcNow;
            await _repository.SaveChangesAsync();
        }

        public async Task<WorkOrderTaskDto> AddTaskAsync(int workOrderId, WorkOrderTaskCreateDto dto)
        {
            if (!await _repository.AnyAsync(w => w.Id == workOrderId))
                throw new NotFoundException($"دستور کار {workOrderId} یافت نشد");
            dto.WorkOrderId = workOrderId;
            var task = _mapper.Map<WorkOrderTaskEntity>(dto);
            await _tasks.AddAsync(task);
            await _tasks.SaveChangesAsync();
            return _mapper.Map<WorkOrderTaskDto>(task);
        }
    }
}
