using Application.DTOs.Library;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class ReservationService : BaseService<ReservationEntity, ReservationDto, ReservationDto, int>, IReservationService
    {
        public ReservationService(
            IRepository<ReservationEntity, int> repository,
            IMapper mapper,
            ILogger<ReservationService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<ReservationDto>> GetByMemberAsync(int memberId)
        {
            var reservations = await _repository.Query()
                .Where(r => r.MemberId == memberId)
                .Include(r => r.Member).ThenInclude(m => m.People)
                .Include(r => r.Catalog)
                .Include(r => r.Asset)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<ReservationDto>>(reservations);
        }

        public async Task<IEnumerable<ReservationDto>> GetByCatalogItemAsync(int catalogItemId)
        {
            var reservations = await _repository.Query()
                .Where(r => r.CatalogId == catalogItemId)
                .Include(r => r.Member).ThenInclude(m => m.People)
                .Include(r => r.Catalog)
                .OrderBy(r => r.PositionInQueue)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<ReservationDto>>(reservations);
        }

        public async Task<IEnumerable<ReservationDto>> GetByStatusAsync(ReservationStatus status)
        {
            var reservations = await _repository.Query()
                .Where(r => r.StatusId == (int)status)
                .Include(r => r.Member).ThenInclude(m => m.People)
                .Include(r => r.Catalog)
                .OrderBy(r => r.ReservationDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<ReservationDto>>(reservations);
        }

        public async Task<IEnumerable<ReservationDto>> GetPendingAsync()
        {
            var reservations = await _repository.Query()
.Where(r => r.StatusId == (int)ReservationStatus.Pending)
                .Include(r => r.Member).ThenInclude(m => m.People)
                .Include(r => r.Catalog)
                .OrderBy(r => r.ReservationDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<ReservationDto>>(reservations);
        }

        public async Task<IEnumerable<ReservationDto>> GetExpiredAsync()
        {
            var now = DateTime.UtcNow;
            var reservations = await _repository.Query()
                .Where(r => r.StatusId == (int)ReservationStatus.Pending && 
                           r.PickupByDate != null && r.PickupByDate < now)
                .Include(r => r.Member).ThenInclude(m => m.People)
                .Include(r => r.Catalog)
                .OrderBy(r => r.PickupByDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<ReservationDto>>(reservations);
        }

        public async Task<int> GetQueuePositionAsync(int reservationId)
        {
            var reservation = await _repository.Query()
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation == null)
                return 0;

            return await _repository.Query()
                .CountAsync(r => r.CatalogId == reservation.CatalogId &&
                               r.StatusId == (int)ReservationStatus.Pending &&
                               r.ReservationDate < reservation.ReservationDate) + 1;
        }

        public async Task<ReservationDto> CancelAsync(int id)
        {
            var reservation = await _repository.GetByIdAsync(id);
            if (reservation == null)
                throw new NotFoundException($"Reservation with ID {id} not found");

            if (reservation.StatusId == (int)ReservationStatus.Fulfilled)
                throw new BadRequestException("Fulfilled reservations cannot be cancelled");

            reservation.StatusId = (int)ReservationStatus.Cancelled;
            
            _repository.Update(reservation);
            await _repository.SaveChangesAsync();

            // Update queue positions for remaining reservations
            await UpdateQueuePositionsAsync(reservation.CatalogId);

            return _mapper.Map<ReservationDto>(reservation);
        }

        public async Task<ReservationDto> FulfillAsync(int id, int assetId)
        {
            var reservation = await _repository.GetByIdAsync(id);
            if (reservation == null)
                throw new NotFoundException($"Reservation with ID {id} not found");

            if (reservation.StatusId != (int)ReservationStatus.Pending)
                throw new BadRequestException("Only pending reservations can be fulfilled");

            reservation.StatusId = (int)ReservationStatus.Fulfilled;
            reservation.PhysicalAssetId = assetId;
            
            _repository.Update(reservation);
            await _repository.SaveChangesAsync();

            // Update queue positions for remaining reservations
            await UpdateQueuePositionsAsync(reservation.CatalogId);

            return _mapper.Map<ReservationDto>(reservation);
        }

        public async Task NotifyNextInQueueAsync(int catalogItemId)
        {
            var nextReservation = await _repository.Query()
                .Where(r => r.CatalogId == catalogItemId && r.StatusId == (int)ReservationStatus.Pending)
                .OrderBy(r => r.PositionInQueue)
                .Include(r => r.Member).ThenInclude(m => m.People)
                .FirstOrDefaultAsync();

            if (nextReservation != null)
            {
                nextReservation.NotificationDate = DateTime.UtcNow;
                nextReservation.NotificationSent = true;
                nextReservation.PickupByDate = DateTime.UtcNow.AddDays(3);
                
                _repository.Update(nextReservation);
                await _repository.SaveChangesAsync();

                // TODO: Send notification to member
                _logger.LogInformation($"Notified member {nextReservation.MemberId} about available reservation {nextReservation.Id}");
            }
        }

        public async Task CleanupExpiredReservationsAsync()
        {
            var expiredReservations = await _repository.Query()
                .Where(r => r.StatusId == (int)ReservationStatus.Pending && 
                           r.PickupByDate != null && r.PickupByDate < DateTime.UtcNow)
                .ToListAsync();

            foreach (var reservation in expiredReservations)
            {
                reservation.StatusId = (int)ReservationStatus.Expired;
                _repository.Update(reservation);
            }

            await _repository.SaveChangesAsync();

            // Update queue positions for affected items
            var catalogItemIds = expiredReservations.Select(r => r.CatalogId).Distinct();
            foreach (var catalogItemId in catalogItemIds)
            {
                await UpdateQueuePositionsAsync(catalogItemId);
                await NotifyNextInQueueAsync(catalogItemId);
            }
        }

        private async Task UpdateQueuePositionsAsync(int catalogItemId)
        {
            var reservations = await _repository.Query()
                .Where(r => r.CatalogId == catalogItemId && r.StatusId == (int)ReservationStatus.Pending)
                .OrderBy(r => r.ReservationDate)
                .ToListAsync();

            for (int i = 0; i < reservations.Count; i++)
            {
                reservations[i].PositionInQueue = i + 1;
                _repository.Update(reservations[i]);
            }

            await _repository.SaveChangesAsync();
        }
    }
}

