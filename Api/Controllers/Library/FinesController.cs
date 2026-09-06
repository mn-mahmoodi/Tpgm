using Api.Controllers;
using Application.DTOs.Library;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Library
{
    [Route("api/fines")]
    public class FinesController : BaseController<FineEntity, FineDto, FineDto, int>
    {
        private readonly IFineService _fineService;

        public FinesController(
            IFineService service,
            ILogger<FinesController> logger)
            : base(service, logger)
        {
            _fineService = service;
        }

        [HttpGet("by-member/{memberId}")]
        public async Task<ActionResult<IEnumerable<FineDto>>> GetByMember(int memberId)
        {
            var result = await _fineService.GetByMemberAsync(memberId);
            return Ok(result);
        }

        [HttpGet("by-member/{memberId}/unpaid")]
        public async Task<ActionResult<IEnumerable<FineDto>>> GetUnpaidByMember(int memberId)
        {
            var result = await _fineService.GetUnpaidByMemberAsync(memberId);
            return Ok(result);
        }

        [HttpGet("by-type/{fineType}")]
        public async Task<ActionResult<IEnumerable<FineDto>>> GetByType(FineType fineType)
        {
            var result = await _fineService.GetByStatusAsync(fineType);
            return Ok(result);
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<FineDto>>> GetOverdue()
        {
            var result = await _fineService.GetOverdueAsync();
            return Ok(result);
        }

        [HttpGet("by-member/{memberId}/total")]
        public async Task<ActionResult<decimal>> GetTotalByMember(int memberId)
        {
            var total = await _fineService.GetTotalUnpaidByMemberAsync(memberId);
            return Ok(total);
        }

        [HttpPost("{id}/pay")]
        public async Task<ActionResult<FineDto>> Pay(int id, [FromBody] PaymentRequest request)
        {
            var result = await _fineService.RecordPaymentAsync(id, request.Amount);
            return Ok(result);
        }

        [HttpPost("{id}/waive")]
        public async Task<ActionResult<FineDto>> Waive(int id, [FromBody] WaiveRequest request)
        {
            var result = await _fineService.WaiveAsync(id, request.Reason, request.WaivedById);
            return Ok(result);
        }
    }

    public class PaymentRequest
    {
        public decimal Amount { get; set; }
    }

    public class WaiveRequest
    {
        public string Reason { get; set; } = string.Empty;
        public int WaivedById { get; set; }
    }
}

