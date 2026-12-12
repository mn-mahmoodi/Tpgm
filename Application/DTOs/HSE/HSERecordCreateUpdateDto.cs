namespace Application.DTOs.HSE
{
    /// <summary>
    /// DTO سبک برای لیست رکوردهای HSE
    /// </summary>
    public class HSERecordListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public short RecordTypeCode { get; set; }
        public string? RecordTypeLabel { get; set; }
        public DateTime IncidentDate { get; set; }
        public short SeverityCode { get; set; }
        public string? SeverityLabel { get; set; }
        public int? AssetId { get; set; }
        public string? AssetTitle { get; set; }
        public int? OrganizationUnitId { get; set; }
        public string? OrganizationUnitTitle { get; set; }
        public short StatusCode { get; set; }
        public string? StatusLabel { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// DTO برای ایجاد رکورد HSE
    /// </summary>
    public class HSERecordCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short RecordTypeCode { get; set; }
        public DateTime IncidentDate { get; set; }
        public short SeverityCode { get; set; }
        public int? AssetId { get; set; }
        public int? OrganizationUnitId { get; set; }
        public string? Location { get; set; }
        public string? ImmediateAction { get; set; }
        public string? RootCause { get; set; }
        public string? CorrectiveAction { get; set; }
        public string? PreventiveAction { get; set; }
    }

    /// <summary>
    /// DTO برای بروزرسانی رکورد HSE
    /// </summary>
    public class HSERecordUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short RecordTypeCode { get; set; }
        public DateTime IncidentDate { get; set; }
        public short SeverityCode { get; set; }
        public int? AssetId { get; set; }
        public int? OrganizationUnitId { get; set; }
        public string? Location { get; set; }
        public string? ImmediateAction { get; set; }
        public string? RootCause { get; set; }
        public string? CorrectiveAction { get; set; }
        public string? PreventiveAction { get; set; }
        public short StatusCode { get; set; }
    }
}
