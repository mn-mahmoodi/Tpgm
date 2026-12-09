    using Api.Configurations;
using Application.DTOs.Maintenance;
using Application.DTOs.WorkOrder;
using Application.Interfaces.WorkOrder;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Api.Controllers.Maintenance
{
    [Route("api/work-orders")]
    [Authorize]
    [ApiResultFilter]
    public class WorkOrdersController : ControllerBase
    {
        private readonly IWorkOrderService _service;
        private readonly IWorkOrderQueryService _query;
        private readonly IWorkOrderCommandService _command;

        public WorkOrdersController(
              IWorkOrderService service,
              IWorkOrderQueryService query,
              IWorkOrderCommandService command
            )
        {
            _service = service;
            _query = query;
            _command = command;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters? p = null)
        {
            var r = await _query.QueryAsync(p ?? new QueryParameters());
            return Ok(new ApiListResult<WorkOrderListDto>(r.Items, r.Page, r.PageSize, r.TotalCount));
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkOrderCreateDto dto)
        { var r = await _command.CreateAsync(dto); return CreatedAtAction(nameof(GetById), new { id = r.Id }, r); }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] WorkOrderUpdateDto dto)
        { await _command.UpdateAsync(id, dto); return NoContent(); }
        [HttpPost("{id:int}/tasks")]
        public async Task<IActionResult> AddTask(int id, [FromBody] WorkOrderTaskCreateDto dto)
            => Ok(await _command.AddTaskAsync(id, dto));
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id) { await _command.SoftDeleteAsync(id); return NoContent(); }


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
