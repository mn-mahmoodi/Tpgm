using Api.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.ActivityReport;
using Application.Services.ActivityReport;
using Application.Interfaces.Common;

namespace Api.Controllers.ActivityReport
{
    [ApiController]
    [Route("api/activity-report-types")]
    [Authorize]
    [ApiResultFilter]
    public class ActivityReportTypesController : ControllerBase
    {
        private readonly IActivityReportTypeService _service;
        private readonly ICurrentUserService _currentUser;

        public ActivityReportTypesController(
            IActivityReportTypeService service,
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
        public async Task<IActionResult> Create([FromBody] CreateActivityReportTypeDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateActivityReportTypeDto dto)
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
