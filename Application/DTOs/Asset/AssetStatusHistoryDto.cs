using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Asset
{
    public class AssetStatusHistoryDto : BaseDto
    {
        public int AssetId { get; set; }
        public string? AssetNumber { get; set; }

        public AssetStatus Status { get; set; }
        public string? StatusName { get; set; }

        public AssetStatus? PreviousStatus { get; set; }
        public string? PreviousStatusName { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public MaintenanceSourceType ChangeSourceType { get; set; }
        public string? ChangeSourceTypeName { get; set; }
        public int? SourceId { get; set; }

        public string? Remarks { get; set; }
    }

    public class CreateAssetStatusDto
    {
        public int AssetId { get; set; }
        public AssetStatus Status { get; set; }            
        public string? Remarks { get; set; }
    }

    public class AssetStatusHistoryCreateDto
    {
        public int AssetId { get; set; }
        public AssetStatus Status { get; set; }
        public string? Remarks { get; set; }
    }

    public class AssetStatusHistoryUpdateDto
    {
        public DateTime? ToDate { get; set; }
        public string? Remarks { get; set; }
    }
}
