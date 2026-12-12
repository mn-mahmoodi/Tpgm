using Api.Configurations;
using Application.DTOs.Common;
using Application.Interfaces.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common;

[ApiController]
[Route("api/attachments")]
[Authorize]
[ApiResultFilter]
public class AttachmentsController : ControllerBase
{
    private readonly IAttachmentService _attachmentService;
    private readonly IVirusScanService _virusScanService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AttachmentsController> _logger;

    public AttachmentsController(
        IAttachmentService attachmentService,
        IVirusScanService virusScanService,
        ICurrentUserService currentUserService,
        ILogger<AttachmentsController> logger)
    {
        _attachmentService = attachmentService;
        _virusScanService = virusScanService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    /// <summary>
    /// آپلود فایل
    /// </summary>
    [HttpPost("upload")]
    [DisableRequestSizeLimit]
    public async Task<ActionResult<AttachmentResponseDto>> Upload(
        [FromForm] IFormFile file,
        [FromForm] string? entityType = null,
        [FromForm] int? entityId = null)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "فایل نمی‌تواند خالی باشد" });

        // بررسی اندازه فایل (100 MB)
        const long maxFileSize = 100 * 1024 * 1024;
        if (file.Length > maxFileSize)
            return BadRequest(new { message = "اندازه فایل بیش‌تر از 100 مگابایت است" });

        // بررسی نوع فایل
        var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png", ".gif", ".txt", ".zip" };
        var fileExtension = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(fileExtension))
            return BadRequest(new { message = "نوع فایل مجاز نیست" });

        // Virus Scan
        using (var stream = file.OpenReadStream())
        {
            var isSafe = await _virusScanService.ScanAsync(stream);
            if (!isSafe)
            {
                _logger.LogWarning($"فایل شامل بدافزار: {file.FileName}");
                return BadRequest(new { message = "فایل شامل بدافزار است" });
            }
        }

        var userId = _currentUserService.UserId;
        var result = await _attachmentService.UploadAsync(
            file,
            entityType,
            entityId,
            userId);

        return Ok(result);
    }

    /// <summary>
    /// آپلود چندین فایل
    /// </summary>
    [HttpPost("upload-multiple")]
    [DisableRequestSizeLimit]
    public async Task<ActionResult<IEnumerable<AttachmentResponseDto>>> UploadMultiple(
        [FromForm] IFormFileCollection files,
        [FromForm] string? entityType = null,
        [FromForm] int? entityId = null)
    {
        if (files == null || files.Count == 0)
            return BadRequest(new { message = "هیچ فایلی آپلود نشد" });

        var results = new List<AttachmentResponseDto>();
        const long maxFileSize = 100 * 1024 * 1024;
        var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png", ".gif", ".txt", ".zip" };
        var userId = _currentUserService.UserId;

        foreach (var file in files)
        {
            if (file.Length == 0 || file.Length > maxFileSize)
                continue;

            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
                continue;

            using (var stream = file.OpenReadStream())
            {
                var isSafe = await _virusScanService.ScanAsync(stream);
                if (!isSafe)
                {
                    _logger.LogWarning($"فایل شامل بدافزار: {file.FileName}");
                    continue;
                }
            }

            var result = await _attachmentService.UploadAsync(
                file,
                entityType,
                entityId,
                userId);

            results.Add(result);
        }

        return Ok(results);
    }

    /// <summary>
    /// دانلود فایل
    /// </summary>
    [HttpGet("download/{attachmentId:int}")]
    public async Task<IActionResult> Download(int attachmentId)
    {
        var attachment = await _attachmentService.GetByIdAsync(attachmentId);
        if (attachment == null)
            return NotFound(new { message = "فایل یافت نشد" });

        var userId = _currentUserService.UserId;
        var hasAccess = await _attachmentService.CheckAccessAsync(attachmentId, userId);
        if (!hasAccess)
            return Forbid();

        var fileStream = await _attachmentService.DownloadAsync(attachmentId);
        return File(fileStream, "application/octet-stream", attachment.FileName);
    }

    /// <summary>
    /// دریافت فایل‌های یک موجودیت
    /// </summary>
    [HttpGet("by-entity")]
    public async Task<ActionResult<IEnumerable<AttachmentDto>>> GetByEntity(
        [FromQuery] string entityType,
        [FromQuery] int entityId)
    {
        var result = await _attachmentService.GetByEntityAsync(entityType, entityId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت اطلاعات فایل
    /// </summary>
    [HttpGet("{attachmentId:int}")]
    public async Task<ActionResult<AttachmentDto>> GetById(int attachmentId)
    {
        var result = await _attachmentService.GetByIdAsync(attachmentId);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// حذف فایل
    /// </summary>
    [HttpDelete("{attachmentId:int}")]
    public async Task<IActionResult> Delete(int attachmentId)
    {
        var userId = _currentUserService.UserId;
        var hasAccess = await _attachmentService.CheckAccessAsync(attachmentId, userId);
        if (!hasAccess)
            return Forbid();

        await _attachmentService.DeleteAsync(attachmentId);
        return NoContent();
    }

    /// <summary>
    /// دانلود چندین فایل به صورت ZIP
    /// </summary>
    [HttpPost("download-zip")]
    public async Task<IActionResult> DownloadZip([FromBody] DownloadZipRequest request)
    {
        var userId = _currentUserService.UserId;
        var zipStream = await _attachmentService.DownloadZipAsync(request.AttachmentIds, userId);
        
        return File(
            zipStream,
            "application/zip",
            $"attachments_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
    }

    /// <summary>
    /// دریافت پیش‌نمایش فایل
    /// </summary>
    [HttpGet("{attachmentId:int}/preview")]
    public async Task<IActionResult> GetPreview(int attachmentId)
    {
        var userId = _currentUserService.UserId;
        var hasAccess = await _attachmentService.CheckAccessAsync(attachmentId, userId);
        if (!hasAccess)
            return Forbid();

        var previewData = await _attachmentService.GetPreviewAsync(attachmentId);
        if (previewData == null)
            return NotFound();

        return Ok(previewData);
    }
}

// ===== DTOs =====

public class DownloadZipRequest
{
    public int[] AttachmentIds { get; set; } = Array.Empty<int>();
}
