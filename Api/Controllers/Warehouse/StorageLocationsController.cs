using Api.Controllers;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse
{
    [Route("api/storage-locations")]
    public class StorageLocationsController : BaseController<LocationEntity, StorageLocationDto, StorageLocationDto, int>
    {
        private readonly IStorageLocationService _locationService;

        public StorageLocationsController(
            IStorageLocationService service,
            ILogger<StorageLocationsController> logger)
            : base(service, logger)
        {
            _locationService = service;
        }

        [HttpGet("by-warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<StorageLocationDto>>> GetByWarehouse(int warehouseId)
        {
            var result = await _locationService.GetByWarehouseAsync(warehouseId);
            return Ok(result);
        }

        [HttpGet("available/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<StorageLocationDto>>> GetAvailable(int warehouseId)
        {
            var result = await _locationService.GetAvailableLocationsAsync(warehouseId);
            return Ok(result);
        }

        [HttpGet("by-code/{code}")]
        public async Task<ActionResult<StorageLocationDto>> GetByCode(string code)
        {
            var result = await _locationService.GetByCodeAsync(code);
            if (result == null)
                return NotFound();
            return Ok(result);
        }
    }
}

