using Api.Configurations;
using Application.DTOs.Auth;
using Application.DTOs.Common;
using Application.Interfaces.Auth;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Auth
{
    [Route("api/user-organization-units")]
    [Authorize]
    [ApiResultFilter]
    public class UserOrganizationUnitsController : BaseController<UserOrganizationUnitEntity, UserOrganizationUnitDto, UserOrganizationUnitDto, int>
    {
        private readonly IUserOrganizationUnitService _userOrgUnitService;

        public UserOrganizationUnitsController(
            IUserOrganizationUnitService userOrgUnitService,
            ILogger<UserOrganizationUnitsController> logger)
            : base(userOrgUnitService, logger)
        {
            _userOrgUnitService = userOrgUnitService;
        }

        /// <summary>
        /// دریافت لیست واحدهای سازمانی یک کاربر
        /// </summary>
        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var result = await _userOrgUnitService.GetByUserIdAsync(userId);
            return Ok(new ApiListResult<UserOrganizationUnitDto>(result, 1, result.Count(), result.Count()));
        }

        /// <summary>
        /// دریافت لیست واحدهای سازمانی  کاربر جاری
        /// </summary>
        [HttpGet("by-current-userId")]
        public async Task<IActionResult> GetByCurrentUserId()
        {
            var result = await _userOrgUnitService.GetByCurrentUserIdAsync();
            return Ok(new ApiListResult<UserOrganizationUnitDto>(result, 1, result.Count(), result.Count()));
        }

        /// <summary>
        /// دریافت لیست کاربران یک واحد سازمانی
        /// </summary>
        [HttpGet("by-unit/{unitId}")]
        public async Task<IActionResult> GetByUnitId(int unitId)
        {
            var result = await _userOrgUnitService.GetByUnitIdAsync(unitId);
            return Ok(new ApiListResult<UserOrganizationUnitDto>(result, 1, result.Count(), result.Count()));
        }

        /// <summary>
        /// تنظیم یک واحد به عنوان واحد اصلی کاربر
        /// </summary>
        [HttpPost("{id}/set-primary")]
        public async Task<IActionResult> SetPrimary(int id)
        {
            var entity = await _userOrgUnitService.GetByIdAsync(id);
            if (entity == null) return NotFound();

            await _userOrgUnitService.SetPrimaryAsync(id, entity.UserId);
            return Ok(new { message = "واحد اصلی با موفقیت تنظیم شد" });
        }
    }
}