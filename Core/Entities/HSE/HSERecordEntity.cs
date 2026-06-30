
namespace Core.Entities
{
    /// <summary>
    /// ثبت روزانه HSE
    /// </summary>
    public class HSERecordEntity : BaseEntity
    {
        public int PeopleId { get; set; }
        public int SafetyOfficerId { get; set; }

        public DateTime RecordDate { get; set; }
        public DateTime Month { get; set; }

        public bool HelmetCompliant { get; set; }
        public bool SafetyShoesCompliant { get; set; }
        public bool HeadphonesCompliant { get; set; }
        public bool WorkClothesCompliant { get; set; }

        public string Comments { get; set; } = string.Empty;
        public int StatusId { get; set; }            // SystemEnumTypes (Pending, Approved, Rejected, SentToFinance)

        public int? ApprovedByManagerId { get; set; }
        public DateTime? ManagerApprovalDate { get; set; }
        public string? ManagerComments { get; set; }

        public virtual PeopleEntity People { get; set; } = null!;
        public virtual UserEntity SafetyOfficer { get; set; } = null!;
        public virtual UserEntity? ApprovedByManager { get; set; }
        public virtual SystemEnumEntity Status { get; set; } = null!;
    }


}