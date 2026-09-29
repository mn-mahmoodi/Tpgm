using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Seed
{
    public static class SystemEnumSeeder
    {
        public static async Task SeedReportSystemEnumsAsync(AppDbContext context)
        {
            var existingParentNames = await context.SystemEnums
                .Where(e => e.ParentId == null)
                .Select(e => e.Name)
                .ToListAsync();

            // ReportRequirementType
            if (!existingParentNames.Contains("ReportRequirementType"))
            {
                var parent = new SystemEnumEntity
                {
                    Code = 5000,
                    Name = "ReportRequirementType",
                    Title = "نوع نیازمندی گزارش",
                    IsActive = true,
                    IsSystem = true,
                    DisplayOrder = 10
                };
                context.SystemEnums.Add(parent);
                await context.SaveChangesAsync();

                var children = new[]
                {
                    new SystemEnumEntity { ParentId = parent.Id, Code = 1, Name = "ReportField", Title = "فیلد پویا", IsSystem = true, DisplayOrder = 1 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 2, Name = "ReportActivity", Title = "فعالیت", IsSystem = true, DisplayOrder = 2 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 3, Name = "GlobalEquipment", Title = "تجهیز مشترک", IsSystem = true, DisplayOrder = 3 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 4, Name = "UnitEquipment", Title = "تجهیز وابسته به واحد", IsSystem = true, DisplayOrder = 4 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 5, Name = "GlobalVisit", Title = "بازدید مشترک", IsSystem = true, DisplayOrder = 5 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 6, Name = "UnitVisit", Title = "بازدید وابسته به واحد", IsSystem = true, DisplayOrder = 6 },
                };
                context.SystemEnums.AddRange(children);
                await context.SaveChangesAsync();
            }

            // ReportFieldType
            if (!existingParentNames.Contains("ReportFieldType"))
            {
                var parent = new SystemEnumEntity { Code = 5100, Name = "ReportFieldType", Title = "نوع فیلد گزارش", IsSystem = true, DisplayOrder = 11 };
                context.SystemEnums.Add(parent);
                await context.SaveChangesAsync();

                var children = new[]
                {
                    new SystemEnumEntity { ParentId = parent.Id, Code = 1, Name = "Number", Title = "عددی", IsSystem = true, DisplayOrder = 1 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 2, Name = "Text", Title = "متن کوتاه", IsSystem = true, DisplayOrder = 2 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 3, Name = "TextArea", Title = "متن بلند", IsSystem = true, DisplayOrder = 3 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 4, Name = "Boolean", Title = "بله/خیر", IsSystem = true, DisplayOrder = 4 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 5, Name = "Date", Title = "تاریخ", IsSystem = true, DisplayOrder = 5 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 6, Name = "Time", Title = "ساعت", IsSystem = true, DisplayOrder = 6 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 7, Name = "Select", Title = "انتخابی", IsSystem = true, DisplayOrder = 7 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 8, Name = "MultiSelect", Title = "چندانتخابی", IsSystem = true, DisplayOrder = 8 },
                };
                context.SystemEnums.AddRange(children);
                await context.SaveChangesAsync();
            }

            // ReportFieldScope
            if (!existingParentNames.Contains("ReportFieldScope"))
            {
                var parent = new SystemEnumEntity { Code = 5200, Name = "ReportFieldScope", Title = "دامنه فیلد", IsSystem = true, DisplayOrder = 12 };
                context.SystemEnums.Add(parent);
                await context.SaveChangesAsync();

                var children = new[]
                {
                    new SystemEnumEntity { ParentId = parent.Id, Code = 1, Name = "ReportLevel", Title = "سطح گزارش", IsSystem = true, DisplayOrder = 1 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 2, Name = "UnitLevel", Title = "سطح واحد/بخش", IsSystem = true, DisplayOrder = 2 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 3, Name = "GlobalEquipment", Title = "تجهیزات مشترک", IsSystem = true, DisplayOrder = 3 },
                };
                context.SystemEnums.AddRange(children);
                await context.SaveChangesAsync();
            }

            // MaintenanceResultSourceType
            if (!existingParentNames.Contains("MaintenanceResultSourceType"))
            {
                var parent = new SystemEnumEntity { Code = 6000, Name = "MaintenanceResultSourceType", Title = "نوع منبع نتیجه فعالیت", IsSystem = true, DisplayOrder = 20 };
                context.SystemEnums.Add(parent);
                await context.SaveChangesAsync();

                var children = new[]
                {
                    new SystemEnumEntity { ParentId = parent.Id, Code = 1, Name = "ReportActivity", Title = "از گزارش بهره‌برداری", IsSystem = true, DisplayOrder = 1 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 2, Name = "WorkOrderTask", Title = "از تسک دستور کار", IsSystem = true, DisplayOrder = 2 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 3, Name = "DirectEntry", Title = "ثبت مستقیم", IsSystem = true, DisplayOrder = 3 },
                };
                context.SystemEnums.AddRange(children);
                await context.SaveChangesAsync();
            }

            // MaintenanceResultStatus
            if (!existingParentNames.Contains("MaintenanceResultStatus"))
            {
                var parent = new SystemEnumEntity { Code = 6100, Name = "MaintenanceResultStatus", Title = "وضعیت نتیجه فعالیت", IsSystem = true, DisplayOrder = 21 };
                context.SystemEnums.Add(parent);
                await context.SaveChangesAsync();

                var children = new[]
                {
                    new SystemEnumEntity { ParentId = parent.Id, Code = 1, Name = "Success", Title = "موفق", IsSystem = true, DisplayOrder = 1 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 2, Name = "Failed", Title = "ناموفق", IsSystem = true, DisplayOrder = 2 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 3, Name = "PartiallyCompleted", Title = "نیمه‌کاره", IsSystem = true, DisplayOrder = 3 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 4, Name = "Pending", Title = "در انتظار بررسی", IsSystem = true, DisplayOrder = 4 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 5, Name = "Cancelled", Title = "لغو شده", IsSystem = true, DisplayOrder = 5 },
                    new SystemEnumEntity { ParentId = parent.Id, Code = 6, Name = "Deferred", Title = "به تعویق افتاده", IsSystem = true, DisplayOrder = 6 },
                };
                context.SystemEnums.AddRange(children);
                await context.SaveChangesAsync();
            }
        }
    }
}
