using Application.DTOs.WorkOrder;
using Core.Entities.WorkOrder;
using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.WorkOrder
{
    public interface ITicketQueryService : IReadService<TicketEntity, TicketListDto, TicketDto, int> { }
    public interface ITicketCommandService
    {
        Task<TicketDto> CreateAsync(TicketCreateDto dto);
        Task UpdateAsync(int id, TicketUpdateDto dto);
        Task<TicketDto> AssignAsync(int id, int userId);
        Task SoftDeleteAsync(int id);
    }
}
