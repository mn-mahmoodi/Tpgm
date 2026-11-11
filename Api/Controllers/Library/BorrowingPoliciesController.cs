using Api.Controllers;
using Application.DTOs.Library;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Library
{
    [Route("api/borrowing-policies")]
    public class BorrowingPoliciesController : BaseController<BorrowingPolicyEntity, BorrowingPolicyDto, BorrowingPolicyDto, int>
    {
        private readonly IBorrowingPolicyService _policyService;

        public BorrowingPoliciesController(
            IBorrowingPolicyService service,
            ILogger<BorrowingPoliciesController> logger)
            : base(service, logger)
        {
            _policyService = service;
        }

        [HttpGet("by-member-type/{memberType}")]
        public async Task<ActionResult<IEnumerable<BorrowingPolicyDto>>> GetByMemberType(MemberType memberType)
        {
            var result = await _policyService.GetByMemberTypeAsync(memberType);
            return Ok(result);
        }

        [HttpGet("by-entry-type/{entryType}")]
        public async Task<ActionResult<IEnumerable<BorrowingPolicyDto>>> GetByEntryType(CatalogType entryType)
        {
            var result = await _policyService.GetByEntryTypeAsync(entryType);
            return Ok(result);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<BorrowingPolicyDto>>> GetActive()
        {
            var result = await _policyService.GetActiveAsync();
            return Ok(result);
        }

        [HttpGet("applicable")]
        public async Task<ActionResult<BorrowingPolicyDto>> GetApplicable(
            [FromQuery] int catalogItemId, 
            [FromQuery] MemberType memberType)
        {
            var result = await _policyService.GetApplicablePolicyAsync(catalogItemId, memberType);
            if (result == null)
                return NotFound("No applicable borrowing policy found");
            return Ok(result);
        }

        [HttpGet("calculate-due-days")]
        public async Task<ActionResult<int>> CalculateDueDays(
            [FromQuery] int catalogItemId, 
            [FromQuery] MemberType memberType)
        {
            var dueDays = await _policyService.CalculateDueDaysAsync(catalogItemId, memberType);
            return Ok(dueDays);
        }

        [HttpGet("calculate-fine")]
        public async Task<ActionResult<decimal>> CalculateFine(
            [FromQuery] int catalogItemId, 
            [FromQuery] MemberType memberType,
            [FromQuery] int overdueDays)
        {
            var fine = await _policyService.CalculateFineAsync(catalogItemId, memberType, overdueDays);
            return Ok(fine);
        }
    }
}

