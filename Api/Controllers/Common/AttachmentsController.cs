using Api.Controllers;
using Application.DTOs.Common;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Enums;
using Infrastructure.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;


namespace Api.Controllers.Common
{
    [Route("api/attachments")]
    public class AttachmentsController : BaseController<AttachmentEntity, AttachmentDto, AttachmentDto, int>
    {
        private readonly IAttachmentService _attachmentService;
        private readonly FileStorageSettings _fileStorageSettings;
        private readonly IWebHostEnvironment _environment;

        public AttachmentsController(
            IAttachmentService service,
            ILogger<AttachmentsController> logger,
            IOptions<FileStorageSettings> fileStorageSettings,
            IWebHostEnvironment environment)
            : base(service, logger)
        {
            _attachmentService = service;
            _fileStorageSettings = fileStorageSettings.Value;
            _environment = environment;
        }



        [HttpPost("Upload")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<AttachmentDto>> UploadAttachment(
            [FromForm] int referenceTypeId,
            [FromForm] int referenceId,
            IFormFile file,
            [FromForm] int attachmentTypeId,
            [FromForm] string? title,
            [FromForm] string? description,
            [FromForm] string? altText,
            [FromForm] bool isPrimary = false)
        {
            if (file == null)
            {
                return BadRequest("No file provided");
            }

            var fileUrl = await SaveFileAsync(file, referenceTypeId, attachmentTypeId, referenceId);

            var attachment = new AttachmentDto
            {
                ReferenceTypeId = referenceTypeId,
                ReferenceId = referenceId,
                AttachmentTypeId = attachmentTypeId,
                FileUrl = fileUrl,
                FileName = file.FileName,
                MimeType = file.ContentType,
                FileSize = file.Length,
                Title = title,
                Description = description,
                AltText = altText,
                IsPrimary = isPrimary,
                SortOrder = 0
            };

            var savedAttachments = await _attachmentService.AddAttachmentsAsync(referenceTypeId, referenceId, new List<AttachmentDto> { attachment });

            return Ok(savedAttachments.FirstOrDefault());
        }


        /// <summary>
        /// Get all attachments for a referenceId
        /// </summary>
        [HttpGet("GetAttachments")]
        public async Task<ActionResult<IEnumerable<AttachmentDto>>> GetAttachments(int referenceType, int referenceId)
        {
            var attachments = await _attachmentService.GetAttachmentsAsync(referenceType, referenceId);
            return Ok(attachments);
        }

        /// <summary>
        /// Delete an attachment
        /// </summary>
        [HttpDelete("DeleteAttachment")]
        public async Task<IActionResult> DeleteAttachment(int attachmentId)
        {
            await _attachmentService.DeleteAttachmentAsync(attachmentId);
            return NoContent();
        }

        /// <summary>
        /// دریافت محتوای فایل پیوست (برای نمایش تصویر در Frontend)
        /// </summary>
        [HttpGet("{id}/content")]
        [AllowAnonymous]
        [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> GetContent(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var uploadPath = _fileStorageSettings.GetAttachmentsFullPath(_environment.ContentRootPath);
            var fileName = Path.GetFileName(dto.FileUrl);
            var filePath = Path.Combine(uploadPath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound(new { message = "File not found on disk" });

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return File(stream, dto.MimeType ?? "application/octet-stream", enableRangeProcessing: true);
        }

        /// <summary>
        /// دریافت تصویر بندانگشتی (یا فایل اصلی اگر بندانگشتی نباشد)
        /// </summary>
        [HttpGet("{id}/thumbnail")]
        [AllowAnonymous]
        [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> GetThumbnail(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();

            var uploadPath = _fileStorageSettings.GetAttachmentsFullPath(_environment.ContentRootPath);
            var serveFile = !string.IsNullOrEmpty(dto.ThumbnailUrl) ? dto.ThumbnailUrl : dto.FileUrl;
            var fileName = Path.GetFileName(serveFile);
            var filePath = Path.Combine(uploadPath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return File(stream, dto.MimeType ?? "application/octet-stream");
        }

        /// <summary>
        /// تنظیم یک پیوست به عنوان تصویر اصلی
        /// </summary>
        [HttpPatch("{id}/set-primary")]
        public async Task<IActionResult> SetPrimary(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();

            await _attachmentService.SetPrimaryAttachmentAsync(dto.ReferenceTypeId, dto.ReferenceId, id);
            return Ok(new { success = true });
        }

        /// <summary>
        /// دریافت لیست پیوست‌های یک موجودیت
        /// </summary>
        [HttpGet("by-reference")]
        public async Task<IActionResult> GetByReference([FromQuery] int referenceType, [FromQuery] int referenceId)
        {
            var attachments = await _attachmentService.GetAttachmentsAsync(referenceType, referenceId);
            return Ok(attachments);
        }

        /// <summary>
        /// دریافت پیوست‌های دارایی (شامل ارث‌بری از کاتالوگ)
        /// </summary>
        [HttpGet("asset/{assetId}")]
        public async Task<IActionResult> GetAssetAttachments(int assetId, [FromServices] IAttachmentInheritanceService inheritanceService)
        {
            var attachments = await inheritanceService.GetAssetAttachmentsAsync(assetId);
            return Ok(attachments);
        }

        /// <summary>
        /// تغییر وضعیت override یک پیوست ارث‌بری شده
        /// </summary>
        [HttpPatch("{id}/toggle-override")]
        public async Task<IActionResult> ToggleOverride(int id, [FromServices] IAttachmentInheritanceService inheritanceService)
        {
            await inheritanceService.ToggleOverrideAsync(id);
            return Ok(new { success = true });
        }

        private async Task<string> SaveFileAsync(IFormFile file, int referenceType, int attachmentType, int referenceId)
        {
            try
            {
                var uploadPath = _fileStorageSettings.GetAttachmentsFullPath(_environment.ContentRootPath);

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var extension = Path.GetExtension(file.FileName);
                var uniqueFileName = $"{referenceType}_{attachmentType}_{referenceId}_{Guid.NewGuid()}{extension}";
                
                var filePath = Path.Combine(uploadPath, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return $"/{_fileStorageSettings.BaseUploadPath}/{_fileStorageSettings.AttachmentsPath}/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error saving file");
                throw;
            }
        }
    }
}

