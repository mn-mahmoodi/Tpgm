namespace Application.DTOs.Asset
{
    public class AssetLocationHistoryDto : BaseDto
    {
        public int AssetId { get; set; }
        public string? AssetNumber { get; set; }

        public int? LocationId { get; set; }
        public string? LocationName { get; set; }
        public string? Code { get; set; }

        public int? HolderId { get; set; }
        public string? HolderName { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Remarks { get; set; }
        public string? LocationFullPath { get; set; }
    }

}