using Core.Enums;

namespace Application.DTOs.ActivityReport
{
    public class AssetLastStatusChangeDto
    {
        public int AssetId { get; set; }
        public AssetStatus? PreviousStatus { get; set; }     // ⭐ enum
        public string? PreviousStatusTitle { get; set; }
        public AssetStatus Status { get; set; }              // ⭐ enum
        public string? StatusTitle { get; set; }
        public DateTime? ChangedAt { get; set; }
        public int? ChangedById { get; set; }
        public string? ChangedByName { get; set; }
        public string? Remarks { get; set; }
    }

}
