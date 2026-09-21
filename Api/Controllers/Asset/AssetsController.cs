using Api.Controllers;
using Application.DTOs.Asset;
using Application.Interfaces.Common;
using Application.Interfaces.Warehouse;
using Application.Services.Maintenance;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Api.Controllers.Asset
{
    [Route("api/assets")]
    public class AssetsController : BaseController<AssetEntity, AssetDto, AssetListDto, int>
    {
        private readonly IAssetService _assetService;
        private readonly IMaintenanceActivitySyncService _syncService;
        private readonly IAttachmentInheritanceService _inheritanceService;
        private readonly IRepository<AttachmentEntity, int> _attachmentRepo;

        public AssetsController(
            IAssetService service,
            IMaintenanceActivitySyncService syncService,
            IAttachmentInheritanceService inheritanceService,
            IRepository<AttachmentEntity, int> attachmentRepo,
            ILogger<AssetsController> logger)
            : base(service, logger)
        {
            _assetService = service;
            _syncService = syncService;
            _inheritanceService = inheritanceService;
            _attachmentRepo = attachmentRepo;
        }

        [HttpGet("by-asset-number/{assetNumber}")]
        public async Task<ActionResult<AssetDto>> GetByAssetNumber(string assetNumber)
        {
            var result = await _assetService.GetByAssetNumberAsync(assetNumber);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("by-barcode/{barcode}")]
        public async Task<ActionResult<AssetDto>> GetByBarcode(string barcode)
        {
            var result = await _assetService.GetByBarcodeAsync(barcode);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("by-catalog-item/{catalogItemId}")]
        public async Task<ActionResult<IEnumerable<AssetListDto>>> GetByCatalogItem(int catalogItemId)
        {
            var result = await _assetService.GetByCatalogItemAsync(catalogItemId);
            return Ok(result);
        }

        [HttpGet("by-location/{locationId}")]
        public async Task<ActionResult<IEnumerable<AssetListDto>>> GetByLocation(int locationId)
        {
            var result = await _assetService.GetByLocationAsync(locationId);
            return Ok(result);
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IEnumerable<AssetListDto>>> GetByStatus(AssetStatus status)
        {
            var result = await _assetService.GetByStatusAsync(status);
            return Ok(result);
        }

        [HttpGet("available/{catalogItemId}")]
        public async Task<ActionResult<IEnumerable<AssetListDto>>> GetAvailable(int catalogItemId)
        {
            var result = await _assetService.GetAvailableAssetsAsync(catalogItemId);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<AssetListDto>>> Search([FromQuery] string term, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _assetService.SearchAsync(term, page, pageSize);
            return Ok(result);
        }

        [HttpPost]
        public override async Task<ActionResult<AssetDto>> Create([FromBody] AssetDto dto)
        {
            var result = await base.Create(dto);

            if (result.Value != null)
            {
                try
                {
                    await _syncService.SyncCatalogToAssetAsync(result.Value.Id);
                    _logger.LogInformation($"Synced catalog activities to asset {result.Value.Id}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error syncing catalog activities to asset {result.Value.Id}");
                }

                try
                {
                    await _inheritanceService.SyncCatalogAttachmentsToAssetAsync(dto.CatalogId, result.Value.Id);
                    _logger.LogInformation($"Synced catalog attachments to asset {result.Value.Id}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error syncing catalog attachments to asset {result.Value.Id}");
                }
            }

            return result;
        }

        [HttpGet("{assetId}/inherited-image")]
        public async Task<IActionResult> GetInheritedImage(int assetId)
        {
            var asset = await _assetService.GetByIdAsync(assetId);
            if (asset == null) return NotFound();

            // 1. Check if asset has its own primary image
            var assetPrimary = _attachmentRepo.Query()
                .Where(a => a.ReferenceTypeId == 1671  // Asset
                         && a.ReferenceId == assetId
                         && a.IsPrimary
                         && !a.IsDeleted)
                .FirstOrDefault();

            if (assetPrimary != null)
                return Ok(new { source = "Asset", attachmentId = assetPrimary.Id, url = assetPrimary.FileUrl });

            // 2. Otherwise get the catalog's primary image
            var catalogPrimary = _attachmentRepo.Query()
                .Where(a => a.ReferenceTypeId == 1670  // Catalog
                         && a.ReferenceId == asset.CatalogId
                         && a.AttachmentTypeId == 1680  // Image
                         && !a.IsDeleted)
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.Id)
                .FirstOrDefault();

            if (catalogPrimary == null)
                return Ok(new { source = "None", attachmentId = (int?)null, url = (string?)null });

            return Ok(new
            {
                source = "Catalog",
                attachmentId = catalogPrimary.Id,
                url = catalogPrimary.FileUrl,
                isReadOnly = true
            });
        }

        [HttpGet("{assetId}/inherited-attachments")]
        public async Task<IActionResult> GetInheritedAttachments(int assetId)
        {
            var asset = await _assetService.GetByIdAsync(assetId);
            if (asset == null) return NotFound();

            var attachments = await _attachmentRepo.Query()
                .Where(a => a.ReferenceTypeId == 1670  // Catalog
                         && a.ReferenceId == asset.CatalogId
                         && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .Select(a => new
                {
                    a.Id,
                    a.FileName,
                    a.MimeType,
                    a.FileSize,
                    a.IsPrimary,
                    a.FileUrl,
                    a.ThumbnailUrl,
                    Source = "Catalog",
                    IsReadOnly = true
                })
                .ToListAsync();

            return Ok(attachments);
        }

        [HttpPost("{assetId}/revert-image")]
        public async Task<IActionResult> RevertToCatalogImage(int assetId)
        {
            var assetPrimaryEntities = _attachmentRepo.Query()
                .Where(a => a.ReferenceTypeId == 1671  // Asset
                         && a.ReferenceId == assetId
                         && a.IsPrimary
                         && !a.IsDeleted)
                .ToList();

            foreach (var att in assetPrimaryEntities)
                att.IsDeleted = true;

            await _attachmentRepo.SaveChangesAsync();
            return Ok();
        }
    }
}

