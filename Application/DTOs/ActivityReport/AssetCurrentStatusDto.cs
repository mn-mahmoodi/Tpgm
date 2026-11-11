using Core.Enums;

namespace Application.DTOs.ActivityReport
{
    public class AssetCurrentStatusDto
    {
        public int AssetId { get; set; }
        public AssetStatus Status { get; set; }              // ⭐ enum
        public string? StatusTitle { get; set; }             // از IEnumLabelProvider
        public DateTime? LastChangedAt { get; set; }
    }

}
