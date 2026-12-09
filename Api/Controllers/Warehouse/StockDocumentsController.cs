using Api.Controllers;
using Application.DTOs.Warehouse;
using Application.Interfaces.Common;
using Application.Interfaces.Warehouse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse
{
    [ApiController]
    [Route("api/stock-documents")]
    [Authorize]
    public class StockDocumentsController : ControllerBase
    {
        private readonly IStockDocumentService _stockDocumentService;
        private readonly ILogger<StockDocumentsController> _logger;

        public StockDocumentsController(
            IStockDocumentService stockDocumentService,
            ILogger<StockDocumentsController> logger)
        {
            _stockDocumentService = stockDocumentService;
            _logger = logger;
        }

        [HttpGet("items/by-catalog-item/{catalogItemId}")]
        public async Task<ActionResult<IEnumerable<StockDocumentItemDto>>> GetItemsByCatalogItem(int catalogItemId)
        {
            try
            {
                var items = await _stockDocumentService.GetItemsByCatalogItemAsync(catalogItemId);

                _logger.LogInformation($"Found {items.Count()} stock document items for catalog item {catalogItemId}");

                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving stock document items for catalog item {catalogItemId}");
                return StatusCode(500, new { message = "Error retrieving stock document items", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StockDocumentDto>> GetById(int id)
        {
            var document = await _stockDocumentService.GetByIdWithDetailsAsync(id);

            if (document == null)
                return NotFound();

            return Ok(document);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockDocumentDto>>> GetAll()
        {
            var documents = await _stockDocumentService.GetAllWithDetailsAsync();
            return Ok(documents);
        }



        [HttpPost]
        public async Task<ActionResult<StockDocumentDto>> Create([FromBody] StockDocumentCreateDto dto, [FromServices] ICurrentUserService user)
        {
            var r = await _stockDocumentService.CreateFromAsync(dto, user.UserId);
            return CreatedAtAction(nameof(GetById), new { id = r.Id }, r);
        }
        [HttpPost("{id}/submit")] public async Task<ActionResult<StockDocumentDto>> Submit(int id) => Ok(await _stockDocumentService.SubmitAsync(id));
        [HttpPost("{id}/approve")] public async Task<ActionResult<StockDocumentDto>> Approve(int id, [FromServices] ICurrentUserService u) => Ok(await _stockDocumentService.ApproveAsync(id, u.UserId));
        [HttpPost("{id}/reject")] public async Task<ActionResult<StockDocumentDto>> Reject(int id, [FromBody] RejectRequest r) => Ok(await _stockDocumentService.RejectAsync(id, r.Reason));
        [HttpPost("{id}/post")] public async Task<ActionResult<StockDocumentDto>> Post(int id) => Ok(await _stockDocumentService.PostAsync(id));
        [HttpPost("{id}/cancel")] public async Task<ActionResult<StockDocumentDto>> Cancel(int id) => Ok(await _stockDocumentService.CancelAsync(id));
        public record RejectRequest(string Reason);

    }
}
