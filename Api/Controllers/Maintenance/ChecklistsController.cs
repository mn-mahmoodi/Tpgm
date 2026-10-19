using Application.DTOs.Checklist;
using Application.DTOs.Maintenance;
using Application.Interfaces.Maintenance;
using Application.Services.Checklist;
using Application.Services.Maintenance;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Infrastructure.Migrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/checklists")]
    public class ChecklistsController
        : BaseController<MaintenanceChecklistEntity, ChecklistDto, ChecklistDto, int>
    {
        private readonly IChecklistService _checklistService;
        private readonly IRepository<MaintenanceChecklistEntity, int> _checklistRepository;

        public ChecklistsController(
            IChecklistService checklistService,
            IRepository<MaintenanceChecklistEntity, int> checklistRepository,
            ILogger<ChecklistsController> logger)
            : base(checklistService, logger)
        {
            _checklistService = checklistService;
            _checklistRepository = checklistRepository;
        }

        /// <summary>
        /// دریافت لیست سوالات چک‌لیست متصل به یک فیلد پویای گزارش
        /// </summary>
        [HttpGet("by-attribute/{attributeId}")]
        public async Task<IActionResult> GetByAttributeId(int attributeId)
        {
            var result = await _checklistService.GetItemsByAttributeIdAsync(attributeId);
            //return Ok(result);
            return Ok(new ApiListResult<ChecklistDto>(result, 1, result.Count, result.Count));

        }

        // ⭐ دریافت چک‌لیست بر اساس مالک
        [HttpGet("by-owner")]
        public async Task<IActionResult> GetByOwner([FromQuery] string ownerType, [FromQuery] int ownerId)
        {
            if (string.IsNullOrEmpty(ownerType))
                return BadRequest("ownerType is required");

            var result = await _checklistService.GetByOwnerAsync(ownerType, ownerId);
            //return Ok(new { isSuccess = true, data = result });
            return Ok(new ApiListResult<ChecklistDto>(result, 1, result.Count, result.Count));

        }

        // ⭐ ذخیره گروهی چک‌لیست
        [HttpPost("bulk-save")]
        public async Task<IActionResult> BulkSave([FromBody] BulkSaveChecklistDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.OwnerType) || dto.OwnerId <= 0)
                return BadRequest("Invalid payload");

            await _checklistService.BulkSaveByOwnerAsync(dto);
            return Ok(new { isSuccess = true, message = "چک‌لیست با موفقیت ذخیره شد" });
            //return Ok(new ApiListResult(new { isSuccess = true, message = "چک‌لیست با موفقیت ذخیره شد" }));

        }

    }
}