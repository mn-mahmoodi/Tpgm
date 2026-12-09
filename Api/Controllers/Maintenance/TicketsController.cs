using Api.Configurations;
using Application.DTOs.WorkOrder;
using Application.Interfaces.WorkOrder;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Maintenance
{
    [ApiController, Route("api/tickets"), Authorize, ApiResultFilter]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketQueryService _q;
        private readonly ITicketCommandService _c;
        public TicketsController(ITicketQueryService q, ITicketCommandService c) { _q = q; _c = c; }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters? p = null)
        {
            var r = await _q.QueryAsync(p ?? new QueryParameters());
            return Ok(new ApiListResult<TicketListDto>(r.Items, r.Page, r.PageSize, r.TotalCount));
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        { var r = await _q.GetByIdAsync(id); return r == null ? NotFound() : Ok(r); }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TicketCreateDto dto)
        { var r = await _c.CreateAsync(dto); return CreatedAtAction(nameof(GetById), new { id = r.Id }, r); }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TicketUpdateDto dto)
        { await _c.UpdateAsync(id, dto); return NoContent(); }
        [HttpPost("{id:int}/assign/{userId:int}")]
        public async Task<IActionResult> Assign(int id, int userId) => Ok(await _c.AssignAsync(id, userId));
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id) { await _c.SoftDeleteAsync(id); return NoContent(); }
    }
}
