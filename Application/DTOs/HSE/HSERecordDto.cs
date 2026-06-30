using Core.Entities;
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
        public DateTime Month { get; set; } // The month being assessed

        // Safety Equipment Compliance
        public bool HelmetCompliant { get; set; }
        public bool SafetyShoesCompliant { get; set; }
        public bool HeadphonesCompliant { get; set; }
        public bool WorkClothesCompliant { get; set; }

        public string Comments { get; set; }
    }

    public class HSERecordAppriveDto : BaseDto<int>
    {
        public int? ApprovedByManagerId { get; set; }
        public DateTime? ManagerApprovalDate { get; set; }
        public string? ManagerComments { get; set; }
    }
}
