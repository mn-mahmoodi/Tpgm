using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.HSE
{
    namespace Application.DTOs.HSE
    {
        public class HSEClearanceDto : BaseDto
        {
            public int WorkOrderId { get; set; }
            public string? WorkOrderNumber { get; set; }

            public HSEClearanceType ClearanceType { get; set; }
            public string? ClearanceTypeName { get; set; }

            public HSEClearanceStatus Status { get; set; }
            public string? StatusName { get; set; }

            public DateTime? StartDate { get; set; }
            public DateTime? ExpiryDate { get; set; }

            public string? Conditions { get; set; }
            public string? Remarks { get; set; }

            public int? RequestedById { get; set; }
            public string? RequestedByName { get; set; }

            public int? ApprovedById { get; set; }
            public string? ApprovedByName { get; set; }
            public DateTime? ApprovedDate { get; set; }

            public bool GasTestCompleted { get; set; }
            public DateTime? GasTestDate { get; set; }
            public string? GasTestResults { get; set; }

            public bool IsSIMOPSConflict { get; set; }
            public string? SIMOPSResolution { get; set; }

            public int? FireWatchPersonId { get; set; }
            public string? FireWatchPersonName { get; set; }

            public int? StandbyPersonId { get; set; }
            public string? StandbyPersonName { get; set; }

            public bool RescuePlanApproved { get; set; }
        }

        public class HSEClearanceListDto : BaseDto
        {
            public string? WorkOrderNumber { get; set; }
            public HSEClearanceType ClearanceType { get; set; }
            public string? ClearanceTypeName { get; set; }
            public HSEClearanceStatus Status { get; set; }
            public string? StatusName { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? ExpiryDate { get; set; }
            public string? RequestedByName { get; set; }
        }

        public class HSEClearanceCreateDto
        {
            public int WorkOrderId { get; set; }
            public HSEClearanceType ClearanceType { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? ExpiryDate { get; set; }
            public string? Conditions { get; set; }
            public string? Remarks { get; set; }
            public bool RequiresGasTest { get; set; }
            public bool RequiresFireWatch { get; set; }
            public bool RequiresStandbyPerson { get; set; }
            public bool RequiresRescuePlan { get; set; }
        }

        public class HSERecordDto : BaseDto
        {
            public int PeopleId { get; set; }
            public string? PeopleFullName { get; set; }

            public int SafetyOfficerId { get; set; }
            public string? SafetyOfficerName { get; set; }

            public DateTime RecordDate { get; set; }
            public DateTime Month { get; set; }

            public bool HelmetCompliant { get; set; }
            public bool SafetyShoesCompliant { get; set; }
            public bool HeadphonesCompliant { get; set; }
            public bool WorkClothesCompliant { get; set; }

            public string Comments { get; set; } = string.Empty;
            public int StatusId { get; set; }
            public string? StatusName { get; set; }
        }
    }

}
