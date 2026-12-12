using Api.Configurations;
using Application.DTOs.WorkOrder;
using Application.Interfaces.Maintenance;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Maintenance;

[ApiController]
[Route("api/work-orders")]
[Authorize]
[ApiResultFilter]
public class WorkOrdersController : ControllerBase
{
    private readonly IWorkOrderQueryService _queryService;
    private readonly IWorkOrderCommandService _commandService;
    private readonly IWorkOrderService _workOrderService;
    private readonly ILogger<WorkOrdersController> _logger;

    public WorkOrdersController(
        IWorkOrderQueryService queryService,
        IWorkOrderCommandService commandService,
        IWorkOrderService workOrderService,
        ILogger<WorkOrdersController> logger)
    {
        _queryService = queryService;
        _commandService = commandService;
        _workOrderService = workOrderService;
        _logger = logger;
    }

    /// <summary>
    /// دریافت لیست دستورات کار
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiListResult<WorkOrderListDto>>> GetAll(
        [FromQuery] QueryParameters? parameters = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 50 };
        var result = await _queryService.QueryAsync(parameters);
        
        return Ok(new ApiListResult<WorkOrderListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    /// <summary>
    /// دریافت جزئیات یک دستور کار
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkOrderDto>> GetById(int id)
    {
        var result = await _queryService.GetByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// ایجاد دستور کار جدید
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<WorkOrderDto>> Create([FromBody] WorkOrderCreateDto dto)
    {
        var result = await _commandService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// بروزرسانی دستور کار
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] WorkOrderUpdateDto dto)
    {
        await _commandService.UpdateAsync(id, dto);
        return NoContent();
    }

    /// <summary>
    /// حذف نرم دستور کار
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _commandService.SoftDeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// افزودن تسک به دستور کار
    /// </summary>
    [HttpPost("{workOrderId:int}/tasks")]
    public async Task<ActionResult<WorkOrderTaskDto>> AddTask(
        int workOrderId,
        [FromBody] WorkOrderTaskCreateDto dto)
    {
        var result = await _commandService.AddTaskAsync(workOrderId, dto);
        return Ok(result);
    }

    /// <summary>
    /// تکمیل دستور کار
    /// </summary>
    [HttpPost("{id:int}/complete")]
    public async Task<ActionResult<WorkOrderDto>> Complete(int id)
    {
        var result = await _workOrderService.CompleteWorkOrderAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// دریافت قطعات مصرفی یک دستور کار
    /// </summary>
    [HttpGet("{workOrderId:int}/parts")]
    public async Task<ActionResult<List<Application.DTOs.Maintenance.MaintenancePartUsageDto>>> GetPartUsages(
        int workOrderId)
    {
        var result = await _workOrderService.GetPartUsagesAsync(workOrderId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت پرسنل یک دستور کار
    /// </summary>
    [HttpGet("{workOrderId:int}/personnel")]
    public async Task<ActionResult<List<Application.DTOs.Maintenance.MaintenancePersonnelUsageDto>>> GetPersonnelUsages(
        int workOrderId)
    {
        var result = await _workOrderService.GetPersonnelUsagesAsync(workOrderId);
        return Ok(result);
    }

    /// <summary>
    /// افزودن قطعه به دستور کار
    /// </summary>
    [HttpPost("{workOrderId:int}/parts")]
    public async Task<ActionResult<Application.DTOs.Maintenance.MaintenancePartUsageDto>> AddPart(
        int workOrderId,
        [FromBody] Application.DTOs.Maintenance.MaintenancePartUsageCreateDto dto)
    {
        var result = await _workOrderService.AddPartToWorkOrderAsync(workOrderId, dto);
        return Ok(result);
    }

    /// <summary>
    /// افزودن پرسنل به دستور کار
    /// </summary>
    [HttpPost("{workOrderId:int}/personnel")]
    public async Task<ActionResult<Application.DTOs.Maintenance.MaintenancePersonnelUsageDto>> AddPersonnel(
        int workOrderId,
        [FromBody] Application.DTOs.Maintenance.MaintenancePersonnelUsageCreateDto dto)
    {
        var result = await _workOrderService.AddPersonnelToWorkOrderAsync(workOrderId, dto);
        return Ok(result);
    }
}
