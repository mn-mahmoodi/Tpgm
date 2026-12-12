using Application.DTOs.Common;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Common
{
    /// <summary>
    /// سرویس مدیریت پیوست‌ها
    /// </summary>
    public interface IAttachmentService : IService<AttachmentEntity, AttachmentDto, AttachmentDto, int>
    {
        /// <summary>
        /// افزودن پیوست‌های متعدد به یک موجودیت مرجع
        /// </summary>
        Task<List<AttachmentDto>> AddAttachmentsAsync(ReferenceType referenceType, int referenceId, List<AttachmentDto> attachmentDtos, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت پیوست‌های مرتبط با یک موجودیت مرجع
        /// </summary>
        Task<IEnumerable<AttachmentDto>> GetAttachmentsAsync(ReferenceType referenceType, int referenceId, CancellationToken cancellationToken = default);

        /// <summary>
        /// حذف پیوست
        /// </summary>
        Task DeleteAttachmentAsync(int attachmentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// تعیین پیوست اصلی برای یک موجودیت مرجع
        /// </summary>
        Task SetPrimaryAttachmentAsync(ReferenceType referenceType, int referenceId, int attachmentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// آپلود فایل و ایجاد پیوست
        /// </summary>
        Task<AttachmentDto> UploadAsync(IFormFile file, ReferenceType referenceType, int referenceId, string? description = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// بررسی دسترسی کاربر به یک پیوست
        /// </summary>
        Task<bool> CheckAccessAsync(int attachmentId, int userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دانلود فایل پیوست
        /// </summary>
        Task<(byte[] FileData, string FileName, string ContentType)> DownloadAsync(int attachmentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت URL موقت برای دانلود
        /// </summary>
        Task<string> GetDownloadUrlAsync(int attachmentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// بررسی و اسکن ویروس فایل آپلود شده
        /// </summary>
        Task<bool> ScanFileAsync(int attachmentId, CancellationToken cancellationToken = default);
    }
}
