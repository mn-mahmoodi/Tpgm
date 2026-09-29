namespace Application.DTOs.Asset
{
    public class AssetStatusDto : BaseDto
    {
        public int AssetId { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetTitle { get; set; }
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public int? PreviousStatusId { get; set; }
        public string? PreviousStatusName { get; set; }
        public int ChangeSourceTypeId { get; set; }
        public string? ChangeSourceTypeName { get; set; }
        public int? SourceId { get; set; }
        public int? OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int? AttributeId { get; set; }
        public string? Remarks { get; set; }
        public DateTime ChangedAt { get; set; }
        public int? ChangedById { get; set; }
        public string? ChangedByName { get; set; }
    }

    public class CreateAssetStatusDto
    {
        public int AssetId { get; set; }
        public int StatusId { get; set; }
        public int ChangeSourceTypeId { get; set; }
        public int? SourceId { get; set; }
        public int? OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int? AttributeId { get; set; }
        public string? Remarks { get; set; }
    }
}
