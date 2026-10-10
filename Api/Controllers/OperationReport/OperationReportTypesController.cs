using Api.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.OperationReport;
using Application.Services.OperationReport;
using Application.Interfaces.Common;

namespace Api.Controllers.OperationReport
{
    [ApiController]
    [Route("api/operation-report-types")]
    [Authorize]
    [ApiResultFilter]
    public class OperationReportTypesController : ControllerBase
    {
        private readonly IOperationReportTypeService _service;
        private readonly ICurrentUserService _currentUser;

        public OperationReportTypesController(
            IOperationReportTypeService service,
            ICurrentUserService currentUser)
        {
            _service = service;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool onlyActive = true)
        {
            var userPermissions = _currentUser.Permissions?.ToList() ?? new List<string>();
            var result = await _service.GetAllAsync(onlyActive, userPermissions, _currentUser.IsAdmin);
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
        public async Task<IActionResult> Create([FromBody] CreateOperationReportTypeDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateOperationReportTypeDto dto)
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
