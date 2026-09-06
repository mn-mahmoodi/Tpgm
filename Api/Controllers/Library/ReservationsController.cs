using Api.Controllers;
using Application.DTOs.Library;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Library
{
    [Route("api/reservations")]
    public class ReservationsController : BaseController<ReservationEntity, ReservationDto, ReservationDto, int>
    {
        private readonly IReservationService _reservationService;

        public ReservationsController(
            IReservationService service,
            ILogger<ReservationsController> logger)
            : base(service, logger)
        {
            _reservationService = service;
        }

        [HttpGet("by-member/{memberId}")]
        public async Task<ActionResult<IEnumerable<ReservationDto>>> GetByMember(int memberId)
        {
            var result = await _reservationService.GetByMemberAsync(memberId);
            return Ok(result);
        }

        [HttpGet("by-catalog-item/{catalogItemId}")]
        public async Task<ActionResult<IEnumerable<ReservationDto>>> GetByCatalogItem(int catalogItemId)
        {
            var result = await _reservationService.GetByCatalogItemAsync(catalogItemId);
            return Ok(result);
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IEnumerable<ReservationDto>>> GetByStatus(ReservationStatus status)
        {
            var result = await _reservationService.GetByStatusAsync(status);
            return Ok(result);
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<ReservationDto>>> GetPending()
        {
            var result = await _reservationService.GetPendingAsync();
            return Ok(result);
        }

        [HttpGet("expired")]
        public async Task<ActionResult<IEnumerable<ReservationDto>>> GetExpired()
        {
            var result = await _reservationService.GetExpiredAsync();
            return Ok(result);
        }

        [HttpGet("{id}/queue-position")]
        public async Task<ActionResult<int>> GetQueuePosition(int id)
        {
            var position = await _reservationService.GetQueuePositionAsync(id);
            return Ok(position);
        }

        [HttpPost("{id}/cancel")]
        public async Task<ActionResult<ReservationDto>> Cancel(int id)
        {
            var result = await _reservationService.CancelAsync(id);
            return Ok(result);
        }

        [HttpPost("{id}/fulfill")]
        public async Task<ActionResult<ReservationDto>> Fulfill(int id, [FromBody] FulfillRequest request)
        {
            var result = await _reservationService.FulfillAsync(id, request.AssetId);
            return Ok(result);
        }

        [HttpPost("notify-next/{catalogItemId}")]
        public async Task<ActionResult> NotifyNext(int catalogItemId)
        {
            await _reservationService.NotifyNextInQueueAsync(catalogItemId);
            return NoContent();
        }

        [HttpPost("cleanup-expired")]
        public async Task<ActionResult> CleanupExpired()
        {
            await _reservationService.CleanupExpiredReservationsAsync();
            return NoContent();
        }
    }

    public class FulfillRequest
    {
        public int AssetId { get; set; }
    }
}

