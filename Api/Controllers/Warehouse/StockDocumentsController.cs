using Api.Configurations;
using Application.DTOs.Warehouse;
using Application.Interfaces.Common;
using Application.Interfaces.Warehouse;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse;

[ApiController]
[Route("api/stock-documents")]
[Authorize]
[ApiResultFilter]
public class StockDocumentsController : ControllerBase
{
    private readonly IStockDocumentService _stockDocumentService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<StockDocumentsController> _logger;

    public StockDocumentsController(
        IStockDocumentService stockDocumentService,
        ICurrentUserService currentUserService,
        ILogger<StockDocumentsController> logger)
    {
        _stockDocumentService = stockDocumentService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// دریافت تمام اسناد موجودی
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StockDocumentDto>>> GetAll()
    {
        var result = await _stockDocumentService.GetAllWithDetailsAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت سند موجودی براساس شناسه
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<StockDocumentDto>> GetById(int id)
    {
        var result = await _stockDocumentService.GetByIdWithDetailsAsync(id);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// دریافت اقلام سند براساس کاتالوگ
    /// </summary>
    [HttpGet("items/by-catalog-item/{catalogItemId:int}")]
    public async Task<ActionResult<IEnumerable<StockDocumentItemDto>>> GetItemsByCatalogItem(
        int catalogItemId)
    {
        var result = await _stockDocumentService.GetItemsByCatalogItemAsync(catalogItemId);
        return Ok(result);
    }

    /// <summary>
    /// ایجاد سند موجودی جدید
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<StockDocumentDto>> Create([FromBody] StockDocumentCreateDto createDto)
    {
        var userId = _currentUserService.UserId;
        var result = await _stockDocumentService.CreateFromAsync(createDto, userId);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// ارسال سند برای تایید
    /// </summary>
    [HttpPost("{id:int}/submit")]
    public async Task<IActionResult> Submit(int id)
    {
        var result = await _stockDocumentService.SubmitAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// تایید سند
    /// </summary>
    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = _currentUserService.UserId;
        var result = await _stockDocumentService.ApproveAsync(id, userId);
        
        return Ok(result);
    }

    /// <summary>
    /// رد کردن سند
    /// </summary>
    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] RejectDocumentDto rejectDto)
    {
        var result = await _stockDocumentService.RejectAsync(id, rejectDto.Reason);
        return Ok(result);
    }

    /// <summary>
    /// انتشار سند (ثبت در سیستم)
    /// </summary>
    [HttpPost("{id:int}/post")]
    public async Task<IActionResult> Post(int id)
    {
        var result = await _stockDocumentService.PostAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// لغو سند
    /// </summary>
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromBody] CancelDocumentDto cancelDto)
    {
        var result = await _stockDocumentService.CancelAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// بروزرسانی سند
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] StockDocumentUpdateDto updateDto)
    {
        var result = await _stockDocumentService.UpdateAsync(id, updateDto);
        return Ok(result);
    }

    /// <summary>
    /// حذف سند
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _stockDocumentService.DeleteAsync(id);
        return NoContent();
    }
}

// ===== Helper DTOs =====

public class RejectDocumentDto
{
    public string? Reason { get; set; }
}

public class CancelDocumentDto
{
    public string? Reason { get; set; }
}

public class StockDocumentUpdateDto
{
    public string? Description { get; set; }
    public List<StockDocumentItemUpdateDto>? Items { get; set; }
}

public class StockDocumentItemUpdateDto
{
    public int Id { get; set; }
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
}
