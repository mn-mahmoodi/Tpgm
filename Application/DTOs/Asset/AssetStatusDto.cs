using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Asset
{
    public class AssetStatusDto : BaseDto
    {
        public int AssetId { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetTitle { get; set; }

        // ⭐ enum (StatusId حذف شد)
        public AssetStatus Status { get; set; }
        public string? StatusName { get; set; }

        public AssetStatus? PreviousStatus { get; set; }
        public string? PreviousStatusName { get; set; }

        public AssetStatusChangeSource ChangeSourceType { get; set; }
        public string? ChangeSourceTypeName { get; set; }

        public int? SourceId { get; set; }
        public int? ActivityReportId { get; set; }
        public int? ActivityReportItemId { get; set; }
        public int? AttributeId { get; set; }
        public string? Remarks { get; set; }
        public DateTime ChangedAt { get; set; }
        public int? ChangedById { get; set; }
        public string? ChangedByName { get; set; }
    }

    public class CreateAssetStatusDto
    {
        public int AssetId { get; set; }
        public AssetStatus Status { get; set; }              // ⭐ enum (was StatusId int)
        public AssetStatusChangeSource ChangeSourceType { get; set; } = AssetStatusChangeSource.ManualEntry;
        public int? SourceId { get; set; }
        public int? ActivityReportId { get; set; }
        public int? ActivityReportItemId { get; set; }
        public int? AttributeId { get; set; }
        public string? Remarks { get; set; }
    }
}
