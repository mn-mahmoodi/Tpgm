using Api.Controllers;
using Application.DTOs.Catalog;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Application.Services.Maintenance;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.Warehouse
{
    [Route("api/catalog-items")]
    public class CatalogItemsController : BaseController<CatalogEntity, CatalogDto, CatalogDto, int>
    {
        private readonly ICatalogItemService _catalogItemService;
        private readonly IMaintenanceActivitySyncService _syncService;
        private readonly IRepository<StockDocumentEntity, int> _stockDocumentRepository;
        private readonly IRepository<StockDocumentItemEntity, int> _stockDocumentItemRepository;
        private readonly IRepository<FiscalYearEntity, int> _fiscalYearRepository;

        public CatalogItemsController(
            ICatalogItemService service,
            IMaintenanceActivitySyncService syncService,
            ILogger<CatalogItemsController> logger,
            IRepository<StockDocumentEntity, int> stockDocumentRepository,
            IRepository<StockDocumentItemEntity, int> stockDocumentItemRepository,
            IRepository<FiscalYearEntity, int> fiscalYearRepository)
            : base(service, logger)
        {
            _catalogItemService = service;
            _syncService = syncService;
            _stockDocumentRepository = stockDocumentRepository;
            _stockDocumentItemRepository = stockDocumentItemRepository;
            _fiscalYearRepository = fiscalYearRepository;
        }

        [HttpGet("by-code/{code}")]
        public async Task<ActionResult<CatalogDto>> GetByCode(string code)
        {
            var result = await _catalogItemService.GetByCodeAsync(code);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("by-category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<CatalogDto>>> GetByCategory(int categoryId)
        {
            var result = await _catalogItemService.GetByCategoryAsync(categoryId);
            return Ok(result);
        }

        [HttpGet("by-entry-type/{entryTypeId}")]
        public async Task<ActionResult<IEnumerable<CatalogDto>>> GetByEntryType(int entryTypeId)
        {
            var result = await _catalogItemService.GetByEntryTypeAsync(entryTypeId);
            return Ok(result);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<CatalogDto>>> GetActive()
        {
            var result = await _catalogItemService.GetActiveItemsAsync();
            return Ok(result);
        }

        [HttpGet("low-stock")]
        public async Task<ActionResult<IEnumerable<CatalogDto>>> GetLowStock()
        {
            var result = await _catalogItemService.GetLowStockItemsAsync();
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<CatalogDto>>> Search([FromQuery] string term, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _catalogItemService.SearchAsync(term, pageSize, pageSize);
            return Ok(result);
        }

        [HttpPost]
        public override async Task<ActionResult<CatalogDto>> Create([FromBody] CatalogDto dto)
        {
            _logger.LogInformation($"Create called - CategoryId: {dto.CategoryId}");
            
            if (dto.CategoryId == 0)
            {
                _logger.LogError("CategoryId is 0 in Create!");
                return BadRequest("CategoryId cannot be 0");
            }
            
            // Create the catalog item
            var result = await _service.CreateAsync(dto);

            // Sync maintenance activities from parent category
            try
            {
                await _syncService.SyncCategoryToCatalogAsync(result.Id);
                _logger.LogInformation($"Synced category activities to catalog {result.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error syncing category activities to catalog {result.Id}");
            }
            
            // Create initial inventory if primary warehouse and initial quantity are specified
            if (dto.PrimaryWarehouseId.HasValue && dto.InitialQuantity.HasValue && dto.InitialQuantity.Value > 0)
            {
                _logger.LogInformation($"Creating initial inventory for item {result.Id} in warehouse {dto.PrimaryWarehouseId.Value}");
                
                try
                {
                    await CreateInitialInventoryAsync(
                        result.Id,
                        dto.PrimaryWarehouseId.Value,
                        dto.InitialQuantity.Value,
                        dto.InitialUnitCost ?? 0
                    );
                    
                    _logger.LogInformation($"Initial inventory created successfully for item {result.Id}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error creating initial inventory for item {result.Id}");
                    // Don't fail the entire operation if inventory creation fails
                    // The item is already created, inventory can be added manually
                }
            }
            
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        
        /// <summary>
        /// Creates or updates initial inventory (opening balance) for a catalog item
        /// Each fiscal year + warehouse combination has ONE opening balance document
        /// </summary>
        private async Task CreateInitialInventoryAsync(int catalogItemId, int warehouseId, decimal quantity, decimal unitCost)
        {
            _logger.LogInformation($"Creating/Updating initial inventory for CatalogItem {catalogItemId} in Warehouse {warehouseId}");
            
            // Get active fiscal year
            var activeFiscalYear = await _fiscalYearRepository.Query()
                .Where(fy => fy.IsActive)
                .FirstOrDefaultAsync();

            if (activeFiscalYear == null)
            {
                _logger.LogError("No active fiscal year found. Cannot create initial inventory.");
                throw new Exception("No active fiscal year found. Please activate a fiscal year before creating initial inventory.");
            }

            _logger.LogInformation($"Using active fiscal year: {activeFiscalYear.Year} (ID: {activeFiscalYear.Id})");

            // Check if an opening balance document exists for this fiscal year + warehouse
            var existingDocument = await _stockDocumentRepository.Query()
                .Where(d => d.DocumentTypeId == (int)StockDocumentType.OpeningBalance &&
                           d.WarehouseId == warehouseId &&
                           d.FiscalYearId == activeFiscalYear.Id)
                .FirstOrDefaultAsync();

            StockDocumentEntity stockDocument;

            if (existingDocument == null)
            {
                // Create new opening balance document for this fiscal year + warehouse
                var documentNumber = $"OB-{activeFiscalYear.Year}-WH{warehouseId:D3}-{DateTime.UtcNow:yyyyMMdd}";
                
                _logger.LogInformation($"Creating new opening balance document: {documentNumber}");
                
                stockDocument = new StockDocumentEntity
                {
                    DocumentTypeId = (int)StockDocumentType.OpeningBalance,
                    DocumentNumber = documentNumber,
                    DocumentDate = activeFiscalYear.StartDate,
                    WarehouseId = warehouseId,
                    FiscalYearId = activeFiscalYear.Id,
                    StatusId = (int)DocumentStatus.Posted, // Auto-post opening balance
                    IsPosted = true,
                    PostedDate = DateTime.UtcNow,
                    ProcessedById = 1, // System user - you may want to get current user ID
                    TotalAmount = 0, // Will be calculated after adding items
                    Notes = $"Opening balance for fiscal year {activeFiscalYear.Year}"
                };
                
                await _stockDocumentRepository.AddAsync(stockDocument);
                await _stockDocumentRepository.SaveChangesAsync();
                
                _logger.LogInformation($"Created opening balance document ID: {stockDocument.Id}");
            }
            else
            {
                stockDocument = existingDocument;
                _logger.LogInformation($"Using existing opening balance document: {stockDocument.DocumentNumber} (ID: {stockDocument.Id})");
            }

            // Check if this catalog item already has an entry in this opening balance document
            var existingItem = await _stockDocumentItemRepository.Query()
                .Where(i => i.StockDocumentId == stockDocument.Id && i.CatalogId == catalogItemId)
                .FirstOrDefaultAsync();

            if (existingItem != null)
            {
                // Update existing item
                _logger.LogInformation($"Updating existing opening balance item for CatalogItem {catalogItemId}");
                
                existingItem.Quantity = quantity;
                existingItem.UnitCost = unitCost;
                existingItem.ToWarehouseId = warehouseId;
                
                _stockDocumentItemRepository.Update(existingItem);
            }
            else
            {
                // Add new item to the opening balance document
                var nextLineNumber = await _stockDocumentItemRepository.Query()
                    .Where(i => i.StockDocumentId == stockDocument.Id)
                    .MaxAsync(i => (int?)i.LineNumber) ?? 0;
                
                _logger.LogInformation($"Adding new opening balance item for CatalogItem {catalogItemId} at line {nextLineNumber + 1}");
                
                var stockDocumentItem = new StockDocumentItemEntity
                {
                    StockDocumentId = stockDocument.Id,
                    LineNumber = nextLineNumber + 1,
                    CatalogId = catalogItemId,
                    Quantity = quantity,
                    UnitCost = unitCost,
                    ToWarehouseId = warehouseId,
                    Notes = "Opening balance"
                };
                
                await _stockDocumentItemRepository.AddAsync(stockDocumentItem);
            }
            
            await _stockDocumentItemRepository.SaveChangesAsync();

            // Recalculate total amount for the document
            var totalAmount = await _stockDocumentItemRepository.Query()
                .Where(i => i.StockDocumentId == stockDocument.Id)
                .SumAsync(i => i.Quantity * i.UnitCost);
            
            stockDocument.TotalAmount = totalAmount;
            _stockDocumentRepository.Update(stockDocument);
            await _stockDocumentRepository.SaveChangesAsync();
            
            _logger.LogInformation($"Initial inventory created/updated successfully. Document total: {totalAmount}");
        }

        /// <summary>
        /// Update or create initial inventory for a catalog item
        /// </summary>
        private async Task UpdateInitialInventoryAsync(int catalogItemId, int warehouseId, decimal quantity, decimal unitCost)
        {
            _logger.LogInformation($"UpdateInitialInventoryAsync called for CatalogItem {catalogItemId}");
            // Reuse the CreateInitialInventoryAsync method as it now handles both create and update
            await CreateInitialInventoryAsync(catalogItemId, warehouseId, quantity, unitCost);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] CatalogDto dto)
        {
            _logger.LogInformation($"Update called for item {id}");
            _logger.LogInformation($"DTO CategoryId: {dto.CategoryId}");
            _logger.LogInformation($"DTO Code: {dto.Code}");
            _logger.LogInformation($"DTO Title: {dto.Title}");
            _logger.LogInformation($"DTO PrimaryWarehouseId: {dto.PrimaryWarehouseId}");
            _logger.LogInformation($"DTO InitialQuantity: {dto.InitialQuantity}");
            _logger.LogInformation($"DTO InitialUnitCost: {dto.InitialUnitCost}");
            
            if (dto.CategoryId == 0)
            {
                _logger.LogError($"CategoryId is 0 for item {id}!");
                return BadRequest("CategoryId cannot be 0");
            }
            
            await _service.UpdateAsync(id, dto);
            
            // Handle initial inventory update if provided
            if (dto.PrimaryWarehouseId.HasValue && dto.InitialQuantity.HasValue && dto.InitialQuantity > 0)
            {
                await UpdateInitialInventoryAsync(id, dto.PrimaryWarehouseId.Value, dto.InitialQuantity.Value, dto.InitialUnitCost ?? 0);
            }
            
            return NoContent();
        }

    }
}

