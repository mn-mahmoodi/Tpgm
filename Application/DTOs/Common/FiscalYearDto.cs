namespace Application.DTOs.Common
{
    public class FiscalYearDto : BaseDto<int>
    {
        public int Year { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsClosed { get; set; }
        public DateTime? ClosedDate { get; set; }
        public string? ClosedBy { get; set; }
        public string? Description { get; set; }
    }
}

