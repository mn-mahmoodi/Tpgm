using Api.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.OperationReport;
using Application.Services.OperationReport;

namespace API.Controllers
{
    [ApiController]
    [Route("api/operation-report-attributes")]
    [Authorize]
    [ApiResultFilter]
    public class OperationReportAttributesController : ControllerBase
    {
        private readonly IOperationReportAttributeService _service;

        public OperationReportAttributesController(IOperationReportAttributeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAttributes(
            [FromQuery] int? requirementTypeId,
            [FromQuery] int? scopeId,
            [FromQuery] int? unitNumber,
            [FromQuery] int? reportTypeId,
            [FromQuery] int? departmentId)
        {
            var result = await _service.GetByFilterAsync(
                requirementTypeId, scopeId, unitNumber, reportTypeId, departmentId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOperationReportAttributeDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateOperationReportAttributeDto dto)
        {
            return Ok(await _service.UpdateAsync(id, dto));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }
}
