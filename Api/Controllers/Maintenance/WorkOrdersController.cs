using Api.Configurations;
using Application.DTOs.Maintenance;
using Application.Interfaces.WorkOrder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Maintenance
{
    [Route("api/work-orders")]
    [Authorize]
    [ApiResultFilter]
    public class WorkOrdersController : ControllerBase
    {
        private readonly IWorkOrderService _service;

        public WorkOrdersController(IWorkOrderService service)
        {
            _service = service;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetById(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound($"WorkOrder {id} not found");
            return Ok(dto);
        }

        [HttpGet("{id:int}/parts")]
        public async Task<ActionResult> GetParts(int id)
        {
            var list = await _service.GetPartUsagesAsync(id);
            return Ok(list);
        }

        [HttpPost("{id:int}/parts")]
        public async Task<ActionResult> AddPart(int id, [FromBody] MaintenancePartUsageCreateDto dto)
        {
            var created = await _service.AddPartToWorkOrderAsync(id, dto);
            return Ok(created);
        }

        [HttpGet("{id:int}/personnel")]
        public async Task<ActionResult> GetPersonnel(int id)
        {
            var list = await _service.GetPersonnelUsagesAsync(id);
            return Ok(list);
        }

        [HttpPost("{id:int}/personnel")]
        public async Task<ActionResult> AddPersonnel(int id, [FromBody] MaintenancePersonnelUsageCreateDto dto)
        {
            var created = await _service.AddPersonnelToWorkOrderAsync(id, dto);
            return Ok(created);
        }

        [HttpPost("{id:int}/complete")]
        public async Task<ActionResult> Complete(int id)
        {
            var dto = await _service.CompleteWorkOrderAsync(id);
            return Ok(dto);
        }
    }
}
