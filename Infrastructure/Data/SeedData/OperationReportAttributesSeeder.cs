using Core.Entities;
using Core.Entities.OperationReport;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infrastructure.Data.SeedData
{
    /// <summary>
    /// گام ۲۸: Seed داده‌های اولیه برای فیلدهای حذف‌شدهٔ هاردکد
    /// (فیلدهای هاردکد به Attributeهای پویا تبدیل شدند)
    /// </summary>
    public static class OperationReportAttributesSeeder
    {
        public static void SeedOperationReportAttributes(this ModelBuilder modelBuilder)
        {
            var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // ===== OperationReportType (۹۰۰۱) =====
            modelBuilder.Entity<OperationReportTypeEntity>().HasData(
                new OperationReportTypeEntity
                {
                    Id = 9001,
                    TypeKey = "OperationDaily",
                    Title = "گزارش روزانه بهره‌برداری",
                    Description = "گزارش روزانه شیفت بهره‌برداری نیروگاه",
                    Icon = "📋",
                    DepartmentId = null,
                    RequiresApproval = true,
                    PermissionId = null,
                    IsActive = true,
                    DisplayOrder = 1,
                    CreateDate = now
                }
            );

            // ===== MaintenanceActivities سوت‌بلوئر (۹۰۰۱/۹۰۰۲) =====
            modelBuilder.Entity<MaintenanceActivityEntity>().HasData(
                new MaintenanceActivityEntity
                {
                    Id = 9001,
                    Name = "تمیزکاری سوت‌بلوئر کوره",
                    ActivityCode = "SOOT-FURNACE",
                    Description = "عملیات سوت‌بلوئر (تمیزکاری) کوره با بخار",
                    ActivityTypeId = 5613, // Inspection
                    EstimatedDurationMinutes = 30,
                    SortOrder = 1,
                    IsActive = true,
                    CreateDate = now
                },
                new MaintenanceActivityEntity
                {
                    Id = 9002,
                    Name = "تمیزکاری سوت‌بلوئر ایرهیتر",
                    ActivityCode = "SOOT-AIR-HEATER",
                    Description = "عملیات سوت‌بلوئر (تمیزکاری) ایرهیتر با بخار",
                    ActivityTypeId = 5613, // Inspection
                    EstimatedDurationMinutes = 30,
                    SortOrder = 2,
                    IsActive = true,
                    CreateDate = now
                }
            );

            // ===== OperationReportAttributes (فیلدهای هاردکد سابق) =====
            modelBuilder.Entity<OperationReportAttributeEntity>().HasData(
                // تعداد غذای مصرفی شیفت — سطح گزارش
                new OperationReportAttributeEntity
                {
                    Id = 10001,
                    RequirementTypeId = 7011, // ReportField
                    ScopeId = 7211,           // ReportLevel
                    AttributeKey = "MealCount",
                    Title = "تعداد غذای مصرفی شیفت",
                    Description = "تعداد وعده غذای مصرفی در طول شیفت",
                    Icon = "🍽️",
                    FieldTypeId = 7111,       // Number
                    DefaultValue = "0",
                    Placeholder = "0",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    ReportTypeId = 9001,
                    DisplayOrder = 1,
                    IsActive = true,
                    CreateDate = now
                },
                // تماس‌های تلفنی خارج از ساعت اداری — سطح گزارش
                new OperationReportAttributeEntity
                {
                    Id = 10002,
                    RequirementTypeId = 7011, // ReportField
                    ScopeId = 7211,           // ReportLevel
                    AttributeKey = "OutsideCalls",
                    Title = "تماس‌های تلفنی خارج از ساعت اداری",
                    Description = "شماره تلفن، نام شخص و موضوع تماس خارج از ساعت اداری",
                    Icon = "📞",
                    FieldTypeId = 7113,       // TextArea
                    Placeholder = "شماره تلفن، نام شخص، موضوع تماس ...",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    ReportTypeId = 9001,
                    DisplayOrder = 2,
                    IsActive = true,
                    CreateDate = now
                },
                // میزان تولید — سطح واحد
                new OperationReportAttributeEntity
                {
                    Id = 10003,
                    RequirementTypeId = 7011, // ReportField
                    ScopeId = 7212,           // UnitLevel
                    AttributeKey = "ProductionMW",
                    Title = "میزان تولید",
                    Description = "میزان تولید لحظه‌ای واحد",
                    Icon = "⚡",
                    FieldTypeId = 7111,       // Number
                    Unit = "MW",
                    DefaultValue = "0",
                    MinValue = 0,
                    MaxValue = 1000,
                    Step = 0.5m,
                    Placeholder = "مقدار تولید",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    ReportTypeId = 9001,
                    DisplayOrder = 1,
                    IsActive = true,
                    CreateDate = now
                },
                // نوع سوخت — سطح واحد (Select از خانوادهٔ FuelType)
                new OperationReportAttributeEntity
                {
                    Id = 10004,
                    RequirementTypeId = 7011, // ReportField
                    ScopeId = 7212,           // UnitLevel
                    AttributeKey = "FuelTypeId",
                    Title = "نوع سوخت",
                    Description = "نوع سوخت مصرفی واحد",
                    Icon = "⛽",
                    FieldTypeId = 7117,       // Select
                    EnumTypeName = "FuelType",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    ReportTypeId = 9001,
                    DisplayOrder = 2,
                    IsActive = true,
                    CreateDate = now
                },
                // بخار مشترک — سطح واحد
                new OperationReportAttributeEntity
                {
                    Id = 10005,
                    RequirementTypeId = 7011, // ReportField
                    ScopeId = 7212,           // UnitLevel
                    AttributeKey = "IsCommonSteamActive",
                    Title = "بخار مشترک فعال",
                    Description = "آیا بخار مشترک فعال است؟",
                    Icon = "♨️",
                    FieldTypeId = 7114,       // Boolean
                    DefaultValue = "false",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    ReportTypeId = 9001,
                    DisplayOrder = 3,
                    IsActive = true,
                    CreateDate = now
                },
                // سوت‌بلوئر کوره — فعالیت نگهداری (سطح واحد)
                new OperationReportAttributeEntity
                {
                    Id = 10006,
                    RequirementTypeId = 7012, // ReportActivity
                    ScopeId = 7212,           // UnitLevel
                    AttributeKey = "SootBlowerFurnace",
                    Title = "سوت‌بلوئر کوره",
                    Description = "انجام عملیات سوت‌بلوئر کوره",
                    Icon = "🧹",
                    MaintenanceActivityId = 9001,
                    RequiresPerformedFlag = true,
                    RequiresNote = true,
                    RequiresDuration = false,
                    RequiresNumericValue = false,
                    RequiresTime = false,
                    RequiresDoer = false,
                    ReportTypeId = 9001,
                    DisplayOrder = 4,
                    IsActive = true,
                    CreateDate = now
                },
                // سوت‌بلوئر ایرهیتر — فعالیت نگهداری (سطح واحد)
                new OperationReportAttributeEntity
                {
                    Id = 10007,
                    RequirementTypeId = 7012, // ReportActivity
                    ScopeId = 7212,           // UnitLevel
                    AttributeKey = "SootBlowerAirHeater",
                    Title = "سوت‌بلوئر ایرهیتر",
                    Description = "انجام عملیات سوت‌بلوئر ایرهیتر",
                    Icon = "🧹",
                    MaintenanceActivityId = 9002,
                    RequiresPerformedFlag = true,
                    RequiresNote = true,
                    RequiresDuration = false,
                    RequiresNumericValue = false,
                    RequiresTime = false,
                    RequiresDoer = false,
                    ReportTypeId = 9001,
                    DisplayOrder = 5,
                    IsActive = true,
                    CreateDate = now
                },
                // توضیحات سوت‌بلوئر — فیلد متن بلند (سطح واحد)
                // طبق نکتهٔ ⚠️ مشخصات: ReportField + TextArea (و نه ReportActivity)
                new OperationReportAttributeEntity
                {
                    Id = 10008,
                    RequirementTypeId = 7011, // ReportField
                    ScopeId = 7212,           // UnitLevel
                    AttributeKey = "SootBlowerNote",
                    Title = "توضیحات سوت‌بلوئر",
                    Description = "زمان اجرا، فشار بخار، نقاط انجام شده، نکات مهم",
                    Icon = "📝",
                    FieldTypeId = 7113,       // TextArea
                    Placeholder = "زمان اجرا، فشار بخار، نقاط انجام شده، نکات مهم ...",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    ReportTypeId = 9001,
                    DisplayOrder = 6,
                    IsActive = true,
                    CreateDate = now
                }
            );
        }
    }
}
