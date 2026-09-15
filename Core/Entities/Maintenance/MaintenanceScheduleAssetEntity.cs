using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// ارتباط برنامه سرویس با Asset خاص
    /// </summary>
    public class MaintenanceScheduleAssetEntity : BaseEntity
    {
        public int MaintenanceScheduleId { get; set; }
        public int AssetId { get; set; }
        public DateTime? LastServiceDate { get; set; }
        public decimal? LastOperatingHours { get; set; }
        public DateTime? NextServiceDate { get; set; }
        public bool IsCustomized { get; set; }

        public virtual MaintenanceScheduleEntity Schedule { get; set; } = null!;
        public virtual AssetEntity Asset { get; set; } = null!;
    }
}
