using Api.Configurations;
using Application.DTOs.Auth;
using Application.DTOs.Common;
using Application.Interfaces.Auth;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Auth;

[ApiController]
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
    [HttpGet("by-user/{userId:int}")]
    public async Task<ActionResult<ApiListResult<UserOrganizationUnitDto>>> GetByUserId(int userId)
    {
        var result = await _userOrgUnitService.GetByUserIdAsync(userId);
        var list = result.ToList();
        return Ok(new ApiListResult<UserOrganizationUnitDto>(list, 1, list.Count, list.Count));
    }

    /// <summary>
    /// دریافت لیست واحدهای سازمانی کاربر جاری
    /// </summary>
    [HttpGet("by-current-user")]
    public async Task<ActionResult<ApiListResult<UserOrganizationUnitDto>>> GetByCurrentUserId()
    {
        var result = await _userOrgUnitService.GetByCurrentUserIdAsync();
        var list = result.ToList();
        return Ok(new ApiListResult<UserOrganizationUnitDto>(list, 1, list.Count, list.Count));
    }

    /// <summary>
    /// دریافت لیست کاربران یک واحد سازمانی
    /// </summary>
    [HttpGet("by-unit/{unitId:int}")]
    public async Task<ActionResult<ApiListResult<UserOrganizationUnitDto>>> GetByUnitId(int unitId)
    {
        var result = await _userOrgUnitService.GetByUnitIdAsync(unitId);
        var list = result.ToList();
        return Ok(new ApiListResult<UserOrganizationUnitDto>(list, 1, list.Count, list.Count));
    }

    /// <summary>
    /// تنظیم یک واحد به عنوان واحد اصلی کاربر
    /// </summary>
    [HttpPost("{id:int}/set-primary")]
    public async Task<ActionResult<object>> SetPrimary(int id)
    {
        var entity = await _userOrgUnitService.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        await _userOrgUnitService.SetPrimaryAsync(id, entity.UserId);
        return Ok(new { message = "واحد اصلی با موفقیت تنظیم شد" });
    }
}
