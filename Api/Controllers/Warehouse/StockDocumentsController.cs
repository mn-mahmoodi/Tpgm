using Api.Controllers;
using Application.DTOs.Warehouse;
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
    }
}
