using Application.DTOs.Library;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IFineService : IService<FineEntity, FineDto, FineDto, int>
    {
        Task<IEnumerable<FineDto>> GetByMemberAsync(int memberId);
        Task<IEnumerable<FineDto>> GetUnpaidByMemberAsync(int memberId);
        Task<IEnumerable<FineDto>> GetByStatusAsync(FineType fineType);
        Task<decimal> GetTotalUnpaidByMemberAsync(int memberId);
        Task<FineDto> RecordPaymentAsync(int id, decimal amount);
        Task<FineDto> WaiveAsync(int id, string reason, int waivedById);
        Task<IEnumerable<FineDto>> GetOverdueAsync();
    }
}

