using Api.Controllers;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse
{
    [Route("api/physical-inventories")]
    public class PhysicalInventoriesController : BaseController<PhysicalInventoryEntity, PhysicalInventoryDto, PhysicalInventoryDto, int>
    {
        private readonly IPhysicalInventoryService _inventoryService;

        public PhysicalInventoriesController(
            IPhysicalInventoryService service,
            ILogger<PhysicalInventoriesController> logger)
            : base(service, logger)
        {
            _inventoryService = service;
        }

        [HttpGet("by-warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<PhysicalInventoryDto>>> GetByWarehouse(int warehouseId)
        {
            var result = await _inventoryService.GetByWarehouseAsync(warehouseId);
            return Ok(result);
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IEnumerable<PhysicalInventoryDto>>> GetByStatus(InventoryCountStatus status)
        {
            var result = await _inventoryService.GetByStatusAsync(status);
            return Ok(result);
        }

        [HttpGet("by-number/{inventoryNumber}")]
        public async Task<ActionResult<PhysicalInventoryDto>> GetByNumber(string inventoryNumber)
        {
            var result = await _inventoryService.GetByInventoryNumberAsync(inventoryNumber);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("in-progress")]
        public async Task<ActionResult<IEnumerable<PhysicalInventoryDto>>> GetInProgress()
        {
            var result = await _inventoryService.GetInProgressAsync();
            return Ok(result);
        }

        [HttpGet("generate-number")]
        public async Task<ActionResult<string>> GenerateNumber()
        {
            var number = await _inventoryService.GenerateInventoryNumberAsync();
            return Ok(number);
        }

        [HttpPost("{id}/start")]
        public async Task<ActionResult<PhysicalInventoryDto>> Start(int id)
        {
            var result = await _inventoryService.StartAsync(id);
            return Ok(result);
        }

        [HttpPost("{id}/complete")]
        public async Task<ActionResult<PhysicalInventoryDto>> Complete(int id)
        {
            var result = await _inventoryService.CompleteAsync(id);
            return Ok(result);
        }

        [HttpPost("{id}/approve")]
        public async Task<ActionResult<PhysicalInventoryDto>> Approve(int id, [FromBody] ApproveInventoryRequest request)
        {
            var result = await _inventoryService.ApproveAsync(id, request.ApprovedById);
            return Ok(result);
        }

        [HttpPost("{id}/cancel")]
        public async Task<ActionResult<PhysicalInventoryDto>> Cancel(int id)
        {
            var result = await _inventoryService.CancelAsync(id);
            return Ok(result);
        }

        [HttpPost("{id}/create-adjustments")]
        public async Task<ActionResult> CreateAdjustments(int id)
        {
            await _inventoryService.CreateAdjustmentsFromVariancesAsync(id);
            return NoContent();
        }
    }

    public class ApproveInventoryRequest
    {
        public int ApprovedById { get; set; }
    }
}

