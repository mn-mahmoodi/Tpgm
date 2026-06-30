namespace Core.Entities
{
    public class HSEClearanceEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public int ClearanceTypeId { get; set; }   // SystemEnumTypes.HSEClearanceType
        public DateTime? StartDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int StatusId { get; set; }          // SystemEnumTypes.HSEClearanceStatus (Requested, Approved, Rejected, Cancelled, NotRequired)
        public string? Conditions { get; set; }
        public int? RequestedById { get; set; }    // User
        public int? ApprovedById { get; set; }     // User
        public DateTime? ApprovedDate { get; set; }
        public string? Remarks { get; set; }

        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual SystemEnumEntity ClearanceType { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual UserEntity? RequestedBy { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
    }
}