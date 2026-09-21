using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// آیتم گزارش مربوط به هر واحد تولیدی (مثلاً واحد ۱ تا ۴)
    /// </summary>
    public class OperationReportItemEntity : BaseEntity
    {
        public int OperationReportId { get; set; }

        /// <summary>
        /// شماره واحد (مثلاً ۱، ۲، ۳، ۴)
        /// </summary>
        public int UnitNumber { get; set; }

        // ===== پارامترهای واحد =====
        /// <summary>
        /// میزان تولید (مگاوات)
        /// </summary>
        public decimal ProductionMW { get; set; }

        /// <summary>
        /// نوع سوخت مصرفی
        /// </summary>
        public int FuelTypeId { get; set; }   // SystemEnumTypes.FuelType

        /// <summary>
        /// آیا بخار مشترک فعال است؟
        /// </summary>
        public bool IsCommonSteamActive { get; set; }

        // ===== عملیات سوت‌بلوئر =====
        /// <summary>
        /// آیا سوت‌بلوئر کوره انجام شده است؟
        /// </summary>
        public bool SootBlowerFurnaceDone { get; set; }

        /// <summary>
        /// آیا سوت‌بلوئر ایرهیتر انجام شده است؟
        /// </summary>
        public bool SootBlowerAirHeaterDone { get; set; }

        /// <summary>
        /// توضیحات سوت‌بلوئر (زمان، فشار، نکات)
        /// </summary>
        public string? SootBlowerNote { get; set; }

        // ===== توضیحات کلی واحد =====
        public string? GeneralNote { get; set; }

        // ===== روابط =====
        public virtual OperationReportEntity OperationReport { get; set; } = null!;
        public virtual SystemEnumEntity FuelType { get; set; } = null!;

        /// <summary>
        /// وضعیت تجهیزات وابسته به این واحد
        /// </summary>
        public virtual ICollection<EquipmentStatusEntity> EquipmentStatuses { get; set; } = new List<EquipmentStatusEntity>();

        /// <summary>
        /// بازدیدهای انجام‌شده برای این واحد
        /// </summary>
        public virtual ICollection<OperationVisitEntity> OperationVisits { get; set; } = new List<OperationVisitEntity>();

        // ===== فیلدهای پویا =====
        public virtual ICollection<ReportFieldValueEntity> DynamicFieldValues { get; set; } = new List<ReportFieldValueEntity>();
        public virtual ICollection<ReportActivityResultEntity> DynamicActivities { get; set; } = new List<ReportActivityResultEntity>();
    }
}
