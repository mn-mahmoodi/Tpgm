namespace Application.DTOs.Checklist
{
    public class ChecklistDto : BaseDto
    {
        public string Text { get; set; } = string.Empty;
        public int InputTypeId { get; set; }                 // FK SystemEnum
        public string? Unit { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public bool IsRequired { get; set; }
        public int SortOrder { get; set; }
    }

    public class ChecklistResultDto
    {
        public int MaintenanceChecklistItemId { get; set; }
        public bool? BooleanValue { get; set; }
        public decimal? NumericValue { get; set; }
        public string? TextValue { get; set; }
        public string? Note { get; set; }
    }

    public class ChecklistItemInputDto
    {
        public int? Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int InputTypeId { get; set; }
        public string? Unit { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public bool IsRequired { get; set; }
        public int SortOrder { get; set; }
    }

    public class BulkSaveChecklistDto
    {
        public string OwnerType { get; set; } = string.Empty;
        public int OwnerId { get; set; }
        public List<ChecklistItemInputDto> Items { get; set; } = new();
    }

}