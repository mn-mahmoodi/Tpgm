using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// ارزیابی ماهانه HSE
    /// </summary>
    public class HSEAssessmentEntity : BaseEntity
    {
        public int PeopleId { get; set; }

        public DateTime AssessmentMonth { get; set; }

        public decimal ComplianceRate { get; set; }
        public int StatusId { get; set; }            // SystemEnumTypes

        public int TotalRecords { get; set; }
        public int CompliantRecords { get; set; }

        public bool SalaryImpact { get; set; }
        public decimal? SalaryDeduction { get; set; }
        public DateTime? SentToFinanceDate { get; set; }

        public virtual PeopleEntity People { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
    }
}
