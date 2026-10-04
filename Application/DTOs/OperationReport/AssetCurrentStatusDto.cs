namespace Application.DTOs.OperationReport
{
    public class AssetCurrentStatusDto
    {
        public int AssetId { get; set; }
        public int StatusId { get; set; }
        public string? StatusTitle { get; set; }
        public DateTime? LastChangedAt { get; set; }
    }
}
