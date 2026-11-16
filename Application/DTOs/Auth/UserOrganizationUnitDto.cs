namespace Application.DTOs.Auth
{
    public class UserOrganizationUnitDto : BaseDto<int>
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }

        public int OrganizationUnitId { get; set; }
        public string? OrganizationUnitName { get; set; }

        public bool IsPrimary { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}