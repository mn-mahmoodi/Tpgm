using Api.Controllers;
using Application.DTOs.Common;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Enums;
using Infrastructure.Configurations;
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
            ReferenceType referenceType,
            int referenceId,
            IFormFile file,
            [FromForm] AttachmentType attachmentType,
            [FromForm] string? title,
            [FromForm] string? description,
            [FromForm] string? altText,
            [FromForm] bool isPrimary = false)
        {
            if (file == null)
            {
                return BadRequest("No file provided");
            }
            /*
            if (string.IsNullOrEmpty(attachmentType))
            {
                return BadRequest("Attachment type is required");
            }
            
            if (!Enum.TryParse<AttachmentType>(attachmentType, true, out var attachmentTypeEnum))
            {
                return BadRequest($"Invalid attachment type: {attachmentType}");
            }
            */
            var fileUrl = await SaveFileAsync(file,referenceType, attachmentType);

            var attachment = new AttachmentDto
            {
                ReferenceType = referenceType,
                ReferenceId = referenceId,
                AttachmentType = attachmentType,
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

            // Save attachment to database via service
            var savedAttachments = await _attachmentService.AddAttachmentsAsync( referenceType, referenceId , new List<AttachmentDto> { attachment });

            return Ok(savedAttachments.FirstOrDefault());
        }


        /// <summary>
        /// Get all attachments for a referenceId
        /// </summary>
        [HttpGet("GetAttachments")]
        public async Task<ActionResult<IEnumerable<AttachmentDto>>> GetAttachments(ReferenceType referenceType, int referenceId)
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

        private async Task<string> SaveFileAsync(IFormFile file, ReferenceType referenceType, AttachmentType fileType)
        {
            try
            {
                var uploadPath = _fileStorageSettings.GetAttachmentsFullPath(_environment.ContentRootPath);

                // Create directory if it doesn't exist
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // Generate unique filename
                var extension = Path.GetExtension(file.FileName);
                //var uniqueFileName = $"{fileType}_{Guid.NewGuid()}{extension}";
                string fileTypeName = Enum.GetName(typeof(ReferenceType), referenceType) + "_"+ Enum.GetName(typeof(AttachmentType), fileType);
                var uniqueFileName = $"{fileTypeName}_{Guid.NewGuid()}{extension}";
                
                var filePath = Path.Combine(uploadPath, uniqueFileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return relative URL
                return $"/{_fileStorageSettings.BaseUploadPath}/{_fileStorageSettings.AttachmentsPath}/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error saving {fileType} file");
                throw;
            }
        }
    }
}

