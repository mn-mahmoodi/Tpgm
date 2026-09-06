using Api.Controllers;
using Application.DTOs.Common;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common
{
    [Route("api/fiscal-years")]
    public class FiscalYearsController : BaseController<FiscalYearEntity, FiscalYearDto, FiscalYearDto, int>
    {
        private readonly IFiscalYearService _fiscalYearService;

        public FiscalYearsController(
            IFiscalYearService service,
            ILogger<FiscalYearsController> logger)
            : base(service, logger)
        {
            _fiscalYearService = service;
        }

        [HttpGet("active")]
        public async Task<ActionResult<FiscalYearDto>> GetActive()
        {
            var result = await _fiscalYearService.GetActiveAsync();
            if (result == null)
                return NotFound("No active fiscal year found");
            return Ok(result);
        }

        [HttpGet("by-year/{year}")]
        public async Task<ActionResult<FiscalYearDto>> GetByYear(int year)
        {
            var result = await _fiscalYearService.GetByYearAsync(year);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost("{id}/close")]
        public async Task<ActionResult<FiscalYearDto>> Close(int id, [FromBody] CloseRequest? request = null)
        {
            var result = await _fiscalYearService.CloseAsync(id, request?.ClosedBy ?? "System");
            return Ok(result);
        }

        [HttpPost("{id}/activate")]
        public async Task<ActionResult<FiscalYearDto>> Activate(int id)
        {
            var result = await _fiscalYearService.ActivateAsync(id);
            return Ok(result);
        }

        [HttpGet("open")]
        public async Task<ActionResult<IEnumerable<FiscalYearDto>>> GetOpen()
        {
            var result = await _fiscalYearService.GetOpenYearsAsync();
            return Ok(result);
        }

        [HttpGet("validate-date")]
        public async Task<ActionResult<bool>> IsDateInOpenYear([FromQuery] DateTime date)
        {
            var result = await _fiscalYearService.IsDateInOpenYearAsync(date);
            return Ok(result);
        }
    }

    public class CloseRequest
    {
        public string? ClosedBy { get; set; }
    }
}

