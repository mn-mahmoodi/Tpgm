
namespace Core.Entities
{
    /// <summary>
    /// سال مالی
    /// </summary>
    public class FiscalYearEntity : BaseEntity
    {
        public int Year { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsClosed { get; set; } = false;
        public DateTime? ClosedDate { get; set; }
        public string? ClosedBy { get; set; }
        public string? Description { get; set; }
    }
}
