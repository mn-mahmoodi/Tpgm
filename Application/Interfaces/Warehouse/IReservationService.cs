using Application.DTOs.Library;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IReservationService : IService<ReservationEntity, ReservationDto, ReservationDto, int>
    {
        Task<IEnumerable<ReservationDto>> GetByMemberAsync(int memberId);
        Task<IEnumerable<ReservationDto>> GetByCatalogItemAsync(int catalogItemId);
        Task<IEnumerable<ReservationDto>> GetByStatusAsync(ReservationStatus status);
        Task<IEnumerable<ReservationDto>> GetPendingAsync();
        Task<IEnumerable<ReservationDto>> GetExpiredAsync();
        Task<int> GetQueuePositionAsync(int reservationId);
        Task<ReservationDto> CancelAsync(int id);
        Task<ReservationDto> FulfillAsync(int id, int assetId);
        Task NotifyNextInQueueAsync(int catalogItemId);
        Task CleanupExpiredReservationsAsync();
    }
}

