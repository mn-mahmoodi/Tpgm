using Api.Controllers;
using Application.DTOs.Library;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Library
{
    [Route("api/members")]
    public class MembersController : BaseController<MemberEntity, MemberDto, MemberDto, int>
    {
        private readonly IMemberService _memberService;

        public MembersController(
            IMemberService service,
            ILogger<MembersController> logger)
            : base(service, logger)
        {
            _memberService = service;
        }

        [HttpGet("by-number/{memberNumber}")]
        public async Task<ActionResult<MemberDto>> GetByMemberNumber(string memberNumber)
        {
            var result = await _memberService.GetByMemberNumberAsync(memberNumber);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("by-type/{memberType}")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetByType(MemberType memberType)
        {
            var result = await _memberService.GetByTypeAsync(memberType);
            return Ok(result);
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetByStatus(MemberStatus status)
        {
            var result = await _memberService.GetByStatusAsync(status);
            return Ok(result);
        }

        [HttpGet("by-warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetByWarehouse(int warehouseId)
        {
            var result = await _memberService.GetByWarehouseAsync(warehouseId);
            return Ok(result);
        }

        [HttpGet("with-fines")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetActiveWithFines()
        {
            var result = await _memberService.GetActiveWithFinesAsync();
            return Ok(result);
        }

        [HttpGet("{memberId}/can-borrow")]
        public async Task<ActionResult<bool>> CanBorrow(int memberId)
        {
            var result = await _memberService.CanBorrowAsync(memberId);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<MemberDto>>> Search([FromQuery] string term, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _memberService.SearchAsync(term, page, pageSize);
            return Ok(result);
        }
    }
}

