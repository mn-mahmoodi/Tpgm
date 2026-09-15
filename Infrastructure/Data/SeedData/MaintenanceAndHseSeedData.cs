using Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Infrastructure.Data.SeedData
{
    public static class MaintenanceAndHseSeedData
    {
        public static void SeedMaintenanceAndHseData(this ModelBuilder modelBuilder)
        {
            var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // ===== PermitType =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5001, ParentId = null, Code = 1, Name = SystemEnumTypes.PermitType, Title = "نوع پرمیت", DisplayOrder = 500, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5101, ParentId = 5001, Code = 1, Name = "HotWork", Title = "پرمیت کار گرم", DisplayOrder = 1, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5102, ParentId = 5001, Code = 2, Name = "ColdWork", Title = "پرمیت کار سرد", DisplayOrder = 2, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5103, ParentId = 5001, Code = 3, Name = "ConfinedSpace", Title = "ورود به فضای بسته", DisplayOrder = 3, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5104, ParentId = 5001, Code = 4, Name = "WorkingAtHeight", Title = "کار در ارتفاع", DisplayOrder = 4, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5105, ParentId = 5001, Code = 5, Name = "ElectricalIsolation", Title = "ایزوله الکتریکی", DisplayOrder = 5, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5106, ParentId = 5001, Code = 6, Name = "Radiography", Title = "پرتونگاری صنعتی", DisplayOrder = 6, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5107, ParentId = 5001, Code = 7, Name = "Excavation", Title = "حفاری", DisplayOrder = 7, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5108, ParentId = 5001, Code = 8, Name = "Lifting", Title = "باربرداری", DisplayOrder = 8, IsActive = true, IsSystem = true, CreateDate = now }
            );

            // ===== RiskLevel =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5201, ParentId = null, Code = 1, Name = SystemEnumTypes.RiskLevel, Title = "سطح ریسک", DisplayOrder = 501, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5211, ParentId = 5201, Code = 1, Name = "Low", Title = "کم", DisplayOrder = 1, IsActive = true, IsSystem = true, Color = "#28a745", CreateDate = now },
                new SystemEnumEntity { Id = 5212, ParentId = 5201, Code = 2, Name = "Medium", Title = "متوسط", DisplayOrder = 2, IsActive = true, IsSystem = true, Color = "#ffc107", CreateDate = now },
                new SystemEnumEntity { Id = 5213, ParentId = 5201, Code = 3, Name = "High", Title = "بالا", DisplayOrder = 3, IsActive = true, IsSystem = true, Color = "#fd7e14", CreateDate = now },
                new SystemEnumEntity { Id = 5214, ParentId = 5201, Code = 4, Name = "Critical", Title = "بحرانی", DisplayOrder = 4, IsActive = true, IsSystem = true, Color = "#dc3545", CreateDate = now }
            );

            // ===== IsolationType =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5301, ParentId = null, Code = 1, Name = SystemEnumTypes.IsolationType, Title = "نوع ایزولاسیون", DisplayOrder = 502, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5311, ParentId = 5301, Code = 1, Name = "Electrical", Title = "ایزوله الکتریکی", DisplayOrder = 1, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5312, ParentId = 5301, Code = 2, Name = "Mechanical", Title = "ایزوله مکانیکی", DisplayOrder = 2, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5313, ParentId = 5301, Code = 3, Name = "Process", Title = "ایزوله فرآیندی", DisplayOrder = 3, IsActive = true, IsSystem = true, CreateDate = now }
            );

            // ===== IsolationStatus =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5401, ParentId = null, Code = 1, Name = SystemEnumTypes.IsolationStatus, Title = "وضعیت ایزولاسیون", DisplayOrder = 503, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5411, ParentId = 5401, Code = 1, Name = "Requested", Title = "درخواست‌شده", DisplayOrder = 1, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5412, ParentId = 5401, Code = 2, Name = "Applied", Title = "اعمال‌شده", DisplayOrder = 2, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5413, ParentId = 5401, Code = 3, Name = "Verified", Title = "تأییدشده", DisplayOrder = 3, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5414, ParentId = 5401, Code = 4, Name = "Removed", Title = "رفع‌شده", DisplayOrder = 4, IsActive = true, IsSystem = true, CreateDate = now }
            );

            // ===== GasTestType =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5501, ParentId = null, Code = 1, Name = SystemEnumTypes.GasTestType, Title = "نوع تست گاز", DisplayOrder = 504, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5511, ParentId = 5501, Code = 1, Name = "O2", Title = "اکسیژن", DisplayOrder = 1, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5512, ParentId = 5501, Code = 2, Name = "LEL", Title = "حد پایین انفجار", DisplayOrder = 2, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5513, ParentId = 5501, Code = 3, Name = "H2S", Title = "سولفید هیدروژن", DisplayOrder = 3, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5514, ParentId = 5501, Code = 4, Name = "CO", Title = "مونوکسید کربن", DisplayOrder = 4, IsActive = true, IsSystem = true, CreateDate = now }
            );

            // ===== MaintenanceActivityType =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5601, ParentId = null, Code = 1, Name = SystemEnumTypes.MaintenanceActivityType, Title = "نوع فعالیت نگهداری", DisplayOrder = 505, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5611, ParentId = 5601, Code = 1, Name = "PM", Title = "نگهداری پیشگیرانه", DisplayOrder = 1, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5612, ParentId = 5601, Code = 2, Name = "CBM", Title = "نگهداری مبتنی بر وضعیت", DisplayOrder = 2, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5613, ParentId = 5601, Code = 3, Name = "Inspection", Title = "بازرسی", DisplayOrder = 3, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5614, ParentId = 5601, Code = 4, Name = "Overhaul", Title = "اورهال", DisplayOrder = 4, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5615, ParentId = 5601, Code = 5, Name = "Calibration", Title = "کالیبراسیون", DisplayOrder = 5, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5616, ParentId = 5601, Code = 6, Name = "Predictive", Title = "پیشگویانه", DisplayOrder = 6, IsActive = true, IsSystem = true, CreateDate = now }
            );

            // ===== MaintenanceTriggerType =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5701, ParentId = null, Code = 1, Name = SystemEnumTypes.MaintenanceTriggerType, Title = "نوع محرک نگهداری", DisplayOrder = 506, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5711, ParentId = 5701, Code = 1, Name = "Time", Title = "زمانی", DisplayOrder = 1, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5712, ParentId = 5701, Code = 2, Name = "OperatingHours", Title = "ساعت کارکرد", DisplayOrder = 2, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5713, ParentId = 5701, Code = 3, Name = "Cycles", Title = "تعداد سیکل", DisplayOrder = 3, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5714, ParentId = 5701, Code = 4, Name = "Condition", Title = "شرطی", DisplayOrder = 4, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5715, ParentId = 5701, Code = 5, Name = "Event", Title = "رویدادی", DisplayOrder = 5, IsActive = true, IsSystem = true, CreateDate = now }
            );

            // ===== MaintenanceCriticality =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5801, ParentId = null, Code = 1, Name = SystemEnumTypes.MaintenanceCriticality, Title = "اهمیت نگهداری", DisplayOrder = 507, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5811, ParentId = 5801, Code = 1, Name = "Critical", Title = "بحرانی", DisplayOrder = 1, IsActive = true, IsSystem = true, Color = "#dc3545", CreateDate = now },
                new SystemEnumEntity { Id = 5812, ParentId = 5801, Code = 2, Name = "Important", Title = "مهم", DisplayOrder = 2, IsActive = true, IsSystem = true, Color = "#fd7e14", CreateDate = now },
                new SystemEnumEntity { Id = 5813, ParentId = 5801, Code = 3, Name = "Normal", Title = "عادی", DisplayOrder = 3, IsActive = true, IsSystem = true, Color = "#28a745", CreateDate = now },
                new SystemEnumEntity { Id = 5814, ParentId = 5801, Code = 4, Name = "Low", Title = "کم", DisplayOrder = 4, IsActive = true, IsSystem = true, Color = "#6c757d", CreateDate = now }
            );

            // ===== MaintenanceExecutionLevel =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5901, ParentId = null, Code = 1, Name = SystemEnumTypes.MaintenanceExecutionLevel, Title = "سطح اجرای نگهداری", DisplayOrder = 508, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5911, ParentId = 5901, Code = 1, Name = "Operator", Title = "اپراتور", DisplayOrder = 1, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5912, ParentId = 5901, Code = 2, Name = "Technician", Title = "تکنسین", DisplayOrder = 2, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5913, ParentId = 5901, Code = 3, Name = "Specialist", Title = "متخصص", DisplayOrder = 3, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5914, ParentId = 5901, Code = 4, Name = "OEM", Title = "سازنده", DisplayOrder = 4, IsActive = true, IsSystem = true, CreateDate = now }
            );

            // ===== MaintenanceTaskType =====
            modelBuilder.Entity<SystemEnumEntity>().HasData(
                new SystemEnumEntity { Id = 5920, ParentId = null, Code = 1, Name = SystemEnumTypes.MaintenanceTaskType, Title = "نوع کار اجرایی", DisplayOrder = 509, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5921, ParentId = 5920, Code = 1, Name = "VisualInspection", Title = "بازرسی بصری", DisplayOrder = 1, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5922, ParentId = 5920, Code = 2, Name = "OilChange", Title = "تعویض روغن", DisplayOrder = 2, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5923, ParentId = 5920, Code = 3, Name = "Greasing", Title = "روغن‌کاری", DisplayOrder = 3, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5924, ParentId = 5920, Code = 4, Name = "Cleaning", Title = "تمیزکاری", DisplayOrder = 4, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5925, ParentId = 5920, Code = 5, Name = "FilterReplacement", Title = "تعویض فیلتر", DisplayOrder = 5, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5926, ParentId = 5920, Code = 6, Name = "BeltReplacement", Title = "تعویض تسمه", DisplayOrder = 6, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5927, ParentId = 5920, Code = 7, Name = "Calibration", Title = "کالیبراسیون", DisplayOrder = 7, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5928, ParentId = 5920, Code = 8, Name = "Alignment", Title = "بالانس و تراز", DisplayOrder = 8, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5929, ParentId = 5920, Code = 9, Name = "Tightening", Title = "سفت‌کاری", DisplayOrder = 9, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5930, ParentId = 5920, Code = 10, Name = "LeakTest", Title = "تست نشتی", DisplayOrder = 10, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5931, ParentId = 5920, Code = 11, Name = "Sampling", Title = "نمونه‌برداری", DisplayOrder = 11, IsActive = true, IsSystem = true, CreateDate = now },
                new SystemEnumEntity { Id = 5932, ParentId = 5920, Code = 12, Name = "Overhaul", Title = "اورهال", DisplayOrder = 12, IsActive = true, IsSystem = true, CreateDate = now }
            );
        }
    }
}
