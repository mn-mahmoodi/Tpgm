using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.HSE
{
    public class HSERecordDto : BaseDto<int>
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

        // StatusId still int (HSERecordEntity.StatusId — unchanged in entity)
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
    }

    public class HSERecordAppriveDto : BaseDto<int>
    {
        public int? ApprovedByManagerId { get; set; }
        public DateTime? ManagerApprovalDate { get; set; }
        public string? ManagerComments { get; set; }
    }

    public class HSEClearanceDto : BaseDto<int>
    {
        public int WorkOrderId { get; set; }
        public HSEClearanceType ClearanceType { get; set; }
        public string? ClearanceTypeName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public HSEClearanceStatus Status { get; set; }
        public string? StatusName { get; set; }
        public string? Conditions { get; set; }
        public int? RequestedById { get; set; }
        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Remarks { get; set; }
        public int? PermitRequirementId { get; set; }
        public int? IsolationCertificateId { get; set; }
        public bool GasTestCompleted { get; set; }
        public DateTime? GasTestDate { get; set; }
        public string? GasTestResults { get; set; }
        public bool IsSIMOPSConflict { get; set; }
        public string? SIMOPSResolution { get; set; }
        public int? FireWatchPersonId { get; set; }
        public int? StandbyPersonId { get; set; }
        public bool RescuePlanApproved { get; set; }
    }

}
