using Api.Controllers;
using Application.DTOs.Asset;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Asset
{
    [Route("api/asset-transactions")]
    public class AssetTransactionsController : BaseController<AssetTransactionEntity, AssetTransactionDto, AssetTransactionDto, int>
    {
        private readonly IAssetTransactionService _transactionService;

        public AssetTransactionsController(
            IAssetTransactionService service,
            ILogger<AssetTransactionsController> logger)
            : base(service, logger)
        {
            _transactionService = service;
        }

        [HttpGet("by-asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<AssetTransactionDto>>> GetByAsset(int assetId)
        {
            var result = await _transactionService.GetByAssetAsync(assetId);
            return Ok(result);
        }

        [HttpGet("by-member/{memberId}")]
        public async Task<ActionResult<IEnumerable<AssetTransactionDto>>> GetByMember(int memberId)
        {
            var result = await _transactionService.GetByMemberAsync(memberId);
            return Ok(result);
        }

        [HttpGet("by-member/{memberId}/active")]
        public async Task<ActionResult<IEnumerable<AssetTransactionDto>>> GetActiveByMember(int memberId)
        {
            var result = await _transactionService.GetActiveByMemberAsync(memberId);
            return Ok(result);
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IEnumerable<AssetTransactionDto>>> GetByStatus(TransactionStatus status)
        {
            var result = await _transactionService.GetByStatusAsync(status);
            return Ok(result);
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<AssetTransactionDto>>> GetOverdue()
        {
            var result = await _transactionService.GetOverdueAsync();
            return Ok(result);
        }

        [HttpGet("active/by-asset/{assetId}")]
        public async Task<ActionResult<AssetTransactionDto>> GetActiveByAsset(int assetId)
        {
            var result = await _transactionService.GetActiveByAssetAsync(assetId);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<AssetTransactionDto>> Checkout([FromBody] CheckoutRequest request)
        {
            var result = await _transactionService.CheckOutAsync(request.AssetId, request.MemberId, request.BorrowingPolicyId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost("{transactionId}/checkin")]
        public async Task<ActionResult<AssetTransactionDto>> Checkin(int transactionId, [FromBody] CheckinRequest? request = null)
        {
            var result = await _transactionService.CheckInAsync(transactionId, request?.Notes);
            return Ok(result);
        }

        [HttpPost("{transactionId}/renew")]
        public async Task<ActionResult<AssetTransactionDto>> Renew(int transactionId)
        {
            var result = await _transactionService.RenewAsync(transactionId);
            return Ok(result);
        }

        [HttpGet("history/{assetId}")]
        public async Task<ActionResult<PagedResult<AssetTransactionDto>>> GetHistory(
            int assetId,
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 20)
        {
            var result = await _transactionService.GetHistoryAsync(assetId, page, pageSize);
            return Ok(result);
        }
    }

    public class CheckoutRequest
    {
        public int AssetId { get; set; }
        public int MemberId { get; set; }
        public int? BorrowingPolicyId { get; set; }
    }

    public class CheckinRequest
    {
        public string? Notes { get; set; }
    }
}

