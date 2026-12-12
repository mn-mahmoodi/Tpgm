using Api.Configurations;
using Application.DTOs.Common;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common;

[ApiController]
[Route("api/organization-units")]
[Authorize]
[ApiResultFilter]
public class OrganizationUnitsController : BaseController<OrganizationUnitEntity, OrganizationUnitDto, OrganizationUnitDto, int>
{
    private readonly IOrganizationUnitService _orgUnitService;

    public OrganizationUnitsController(
        IOrganizationUnitService orgUnitService,
        ILogger<OrganizationUnitsController> logger)
        : base(orgUnitService, logger)
    {
        _orgUnitService = orgUnitService;
    }

    /// <summary>
    /// دریافت درخت کامل واحدهای سازمانی
    /// </summary>
    [HttpGet("tree")]
    public async Task<ActionResult<IEnumerable<OrganizationUnitDto>>> GetTree()
    {
        var result = await _orgUnitService.GetTreeAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت زیرمجموعه‌های یک واحد
    /// </summary>
    [HttpGet("{id:int}/children")]
    public async Task<ActionResult<IEnumerable<OrganizationUnitDto>>> GetChildren(int id)
    {
        var result = await _orgUnitService.GetChildrenAsync(id);
        return Ok(result);
    }
}
