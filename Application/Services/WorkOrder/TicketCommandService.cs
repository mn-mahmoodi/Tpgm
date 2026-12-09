using Application.DTOs.WorkOrder;
using Application.Interfaces.WorkOrder;
using AutoMapper;
using Core.Entities.WorkOrder;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.WorkOrder
{
    public class TicketCommandService : BaseWriteService<TicketEntity, TicketCreateDto, TicketUpdateDto, TicketDto, int>, ITicketCommandService
    {
        public TicketCommandService(IRepository<TicketEntity, int> repo, IMapper mapper, ILogger<TicketCommandService> logger)
            : base(repo, mapper, logger) { }

        public override async Task<TicketDto> CreateAsync(TicketCreateDto dto)
        {
            var entity = _mapper.Map<TicketEntity>(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return _mapper.Map<TicketDto>(entity);
        }

        public override async Task UpdateAsync(int id, TicketUpdateDto dto)
        {
            var entity = await _repository.GetByIdAsync(id) ?? throw new NotFoundException($"تیکت {id} یافت نشد");
            if (entity.Status == TicketStatus.Closed) throw new BadRequestException("تیکت بسته‌شده قابل ویرایش نیست");
            var old = entity.Status;
            _mapper.Map(dto, entity);
            if (old != entity.Status)
            {
                if (entity.Status == TicketStatus.Resolved) entity.ResolvedDate = DateTime.UtcNow;
                if (entity.Status == TicketStatus.Closed) entity.ClosedDate = DateTime.UtcNow;
            }
            await _repository.SaveChangesAsync();
        }

        public async Task<TicketDto> AssignAsync(int id, int userId)
        {
            var entity = await _repository.GetByIdAsync(id) ?? throw new NotFoundException($"تیکت {id} یافت نشد");
            entity.AssignedToId = userId;
            if (entity.Status is TicketStatus.New or TicketStatus.Reviewing)
                entity.Status = TicketStatus.Assigned;
            await _repository.SaveChangesAsync();
            return _mapper.Map<TicketDto>(entity);
        }
    }
}
