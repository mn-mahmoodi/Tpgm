using Core.Enums;

namespace Core.Entities.Common
{
    /// <summary>
    /// نظرات غیررسمی، اطلاعات تکمیلی و توضیحات برای موجودیت‌های مختلف
    /// </summary>
    public class CommentEntity : BaseEntity
    {
        /// <summary>
        /// نوع موجودیت مرجع (از SystemEnumTypes.EntityType)
        /// </summary>
        public ReferenceType ReferenceType { get; set; } = ReferenceType.Catalogs;   // ⭐ enum (FK_RefrenceType) — smallint؛ جایگزین ReferenceTypeId + navigation

        /// <summary>
        /// شناسه موجودیت مرجع
        /// </summary>
        public int ReferenceId { get; set; }

        /// <summary>
        /// متن نظر یا توضیح
        /// </summary>
        public string Comment { get; set; } = string.Empty;

        /// <summary>
        /// لیست شناسه‌های پیوست‌ها (آپلود شده در AttachmentEntity)
        /// </summary>
        public bool HasAttachments { get; set; } = false;

        /// <summary>
        /// آیا نظر داخلی است (فقط برای کاربران خاص قابل مشاهده است)؟
        /// </summary>
        public bool IsInternal { get; set; } = false;

        /// <summary>
        /// آیا این نظر یک اقدام رسمی گردش کار است؟ (در غیر این صورت غیررسمی)
        /// </summary>
        public bool IsWorkflowAction { get; set; } = false;

        /// <summary>
        /// متادیتای اضافی (JSON) برای ذخیره اطلاعات ساختاریافته (مانند مدل کالا، نقشه، مشخصات فنی)
        /// </summary>
        public string? MetadataJson { get; set; }

        // روابط
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
    }

}