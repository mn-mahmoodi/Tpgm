using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// گواهی ایزولاسیون (Isolation Certificate)
    /// پیش‌نیاز صدور هر پرمیت کار در نیروگاه است.
    /// </summary>
    public class IsolationCertificateEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }

        [Required, MaxLength(50)]
        public string CertificateNumber { get; set; } = string.Empty;

        /// <summary>
        /// نوع ایزولاسیون (SystemEnumTypes.IsolationType)
        /// </summary>
        public int IsolationTypeId { get; set; }

        [MaxLength(500)]
        public string IsolationPoint { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? IsolationMethod { get; set; }

        public DateTime IsolatedAt { get; set; }
        public DateTime? DeIsolatedAt { get; set; }

        /// <summary>
        /// وضعیت (SystemEnumTypes.IsolationStatus)
        /// </summary>
        public int StatusId { get; set; }

        public int? RequestedById { get; set; }
        public int? VerifiedById { get; set; }
        public DateTime? VerifiedDate { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // ===== روابط =====
        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual SystemEnumEntity IsolationType { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual UserEntity? RequestedBy { get; set; }
        public virtual UserEntity? VerifiedBy { get; set; }

        public virtual ICollection<HSEClearanceEntity> HSEClearances { get; set; }
            = new List<HSEClearanceEntity>();
    }
}
