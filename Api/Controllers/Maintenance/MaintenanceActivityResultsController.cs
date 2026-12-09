using Api.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Maintenance;
using Application.Services.Maintenance;

namespace API.Controllers
{
    [ApiController]
    [Route("api/maintenance-activity-results")]
    [Authorize]
    [ApiResultFilter]
    public class MaintenanceActivityResultsController : ControllerBase
    {
        private readonly IMaintenanceActivityResultService _service;

        public MaintenanceActivityResultsController(IMaintenanceActivityResultService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Query([FromQuery] MaintenanceActivityResultQueryParams parameters)
        {
            return Ok(await _service.QueryAsync(parameters));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MaintenanceActivityResultCreateDto  dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MaintenanceActivityResultCreateDto  dto)
        {
            return Ok(await _service.UpdateAsync(id, dto));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }

        [HttpGet("by-activity/{maintenanceActivityId}")]
        public async Task<IActionResult> GetByActivity(int maintenanceActivityId)
        {
            return Ok(await _service.GetHistoryByActivityAsync(maintenanceActivityId));
        }

        [HttpGet("by-asset/{assetId}")]
        public async Task<IActionResult> GetByAsset(int assetId)
        {
            return Ok(await _service.GetHistoryByAssetAsync(assetId));
        }

        // ===== پشتیبانی WorkOrder / مصرف قطعات و نیروی انسانی (مورد استفاده فرانت‌اند) =====

        [HttpPost("from-work-order-task/{taskId:int}")]
        public async Task<IActionResult> CreateFromWorkOrderTask(int taskId)
        {
            var entity = await _service.CreateFromWorkOrderTaskAsync(taskId);
            var dto = await _service.GetByIdAsync(entity.Id);
            return Ok(dto);
        }

        [HttpPost("{id:int}/parts")]
        public async Task<IActionResult> AddPart(int id, [FromBody] MaintenancePartUsageCreateDto dto)
        {
            var created = await _service.AddPartToResultAsync(id, dto);
            return Ok(created);
        }

        [HttpDelete("{id:int}/parts/{partUsageId:int}")]
        public async Task<IActionResult> DeletePart(int id, int partUsageId)
        {
            await _service.DeletePartFromResultAsync(id, partUsageId);
            return Ok();
        }

        [HttpPost("{id:int}/personnel")]
        public async Task<IActionResult> AddPersonnel(int id, [FromBody] MaintenancePersonnelUsageCreateDto dto)
        {
            var created = await _service.AddPersonnelToResultAsync(id, dto);
            return Ok(created);
        }

        [HttpDelete("{id:int}/personnel/{personnelUsageId:int}")]
        public async Task<IActionResult> DeletePersonnel(int id, int personnelUsageId)
        {
            await _service.DeletePersonnelFromResultAsync(id, personnelUsageId);
            return Ok();
        }
    }
}
