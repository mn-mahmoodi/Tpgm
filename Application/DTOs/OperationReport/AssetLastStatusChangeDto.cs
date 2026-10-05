namespace Application.DTOs.OperationReport
{
    public class AssetLastStatusChangeDto
    {
        public int AssetId { get; set; }
        public int? PreviousStatusId { get; set; }
        public string? PreviousStatusTitle { get; set; }
        public int StatusId { get; set; }
        public string? StatusTitle { get; set; }
        public DateTime? ChangedAt { get; set; }
        public int? ChangedById { get; set; }
        public string? ChangedByName { get; set; }
        public string? Remarks { get; set; }
    }
}
