using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// جدول خودارجاع برای مدیریت تمام Enumهای پویا
    /// </summary>
    public class SystemEnumEntity : BaseEntity
    {
        public int? ParentId { get; set; }
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// آیا مقدار سیستمی است و قابل حذف نیست؟
        /// </summary>
        public bool IsSystem { get; set; } = true;
        public string? Icon { get; set; }
        public string? Color { get; set; }

        /// <summary>
        /// رنگ نشانگر وضعیت
        /// </summary>
        public string? BadgeColor { get; set; }

        /// <summary>
        /// متادیتای اضافی به صورت JSON
        /// </summary>
        public string? Metadata { get; set; }

        /// <summary>
        /// کلید بومی‌سازی
        /// </summary>
        public string? LocalizationKey { get; set; }

        // روابط
        public virtual SystemEnumEntity? Parent { get; set; }
        public virtual ICollection<SystemEnumEntity> Children { get; set; } = new List<SystemEnumEntity>();
    }

    /// <summary>
    /// ثابت‌های کد Enumها برای استفاده در کوئری‌ها
    /// </summary>
    public static class SystemEnumTypes
    {
        public const string EntryType = "EntryType";
        public const string CirculationMode = "CirculationMode";
        public const string AssetStatus = "AssetStatus";
        public const string Condition = "Condition";
        public const string MemberType = "MemberType";
        public const string MemberStatus = "MemberStatus";
        public const string TransactionType = "TransactionType";
        public const string TransactionStatus = "TransactionStatus";
        public const string ReservationStatus = "ReservationStatus";
        public const string FineType = "FineType";
        public const string MaintenanceType = "MaintenanceType";
        public const string MaintenanceStatus = "MaintenanceStatus";
        public const string NotificationMethod = "NotificationMethod";
        public const string DocumentStatus = "DocumentStatus";
        public const string StockDocumentType = "StockDocumentType";
        public const string WarehouseType = "WarehouseType";
        public const string LocationType = "LocationType";
        public const string InventoryCountType = "InventoryCountType";
        public const string InventoryCountStatus = "InventoryCountStatus";
        public const string VarianceResolution = "VarianceResolution";
        public const string AdjustmentType = "AdjustmentType";
        public const string AdjustmentReason = "AdjustmentReason";
        public const string AttributeDataType = "AttributeDataType";
        public const string TicketCategory = "TicketCategory";
        public const string TicketPriority = "TicketPriority";
        public const string TicketStatus = "TicketStatus";
        public const string WorkOrderStatus = "WorkOrderStatus";
        public const string WorkOrderTaskStatus = "WorkOrderTaskStatus";
        public const string RequisitionStatus = "RequisitionStatus";
        public const string RequisitionPriority = "RequisitionPriority";
        public const string PurchaseRequisitionStatus = "PurchaseRequisitionStatus";
        public const string PurchaseRequisitionPurpose = "PurchaseRequisitionPurpose";
        public const string AssetTaggingStatus = "AssetTaggingStatus";
        public const string ScheduleType = "ScheduleType";
        public const string ScheduleInstanceStatus = "ScheduleInstanceStatus";
        public const string SkillLevel = "SkillLevel";
        public const string WorkOrderReason = "WorkOrderReason";
        public const string FuelType = "FuelType";
        public const string OperationShift = "OperationShift";
        public const string ShiftType = "ShiftType";
        public const string EquipmentStatus = "EquipmentStatus";
        public const string VisitType = "VisitType";
        public const string SootBlowerArea = "SootBlowerArea";
        public const string TagType = "TagType";
        public const string CostCenterType = "CostCenterType";
        public const string WorkflowActionType = "WorkflowActionType";
        public const string WorkflowInstanceStatus = "WorkflowInstanceStatus";
        public const string WorkflowTaskStatus = "WorkflowTaskStatus";
        public const string HSEClearanceType = "HSEClearanceType";
        public const string HSEClearanceStatus = "HSEClearanceStatus";
        public const string DocumentType = "DocumentType";
        public const string AuthenticationType = "AuthenticationType";
        public const string AssetAttributeType = "AssetAttributeType";
        public const string ReportRequirementType = "ReportRequirementType";
        // ==== انواع جدید برای نگهداری و HSE ====
        public const string MaintenanceActivityType = "MaintenanceActivityType";
        public const string MaintenanceTriggerType = "MaintenanceTriggerType";
        public const string MaintenanceCriticality = "MaintenanceCriticality";
        public const string MaintenanceExecutionLevel = "MaintenanceExecutionLevel";
        public const string PermitType = "PermitType";
        public const string RiskLevel = "RiskLevel";
        public const string IsolationType = "IsolationType";
        public const string IsolationStatus = "IsolationStatus";
        public const string GasTestType = "GasTestType";
        public const string MaintenanceTaskType = "MaintenanceTaskType";
        // ==== انواع جدید برای سیستم گزارش پویا ====
        public const string ReportFieldType = "ReportFieldType";
        public const string ReportFieldScope = "ReportFieldScope";
        public const string ReportActivityType = "ReportActivityType";
        // ==== انواع جدید برای نتیجه فعالیت نگهداری ====
        public const string MaintenanceResultSourceType = "MaintenanceResultSourceType";
        public const string MaintenanceResultStatus = "MaintenanceResultStatus";
        // ===== ثابت‌های جدید برای گزارش پویا =====
        public const string AssetStatusChangeSource = "AssetStatusChangeSource";
    }

}
