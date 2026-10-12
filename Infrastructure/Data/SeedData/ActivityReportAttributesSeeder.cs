using Core.Entities;
using Core.Entities.ActivityReport;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infrastructure.Data.SeedData
{
    /// <summary>
    /// گام ۲۸: Seed داده‌های اولیه برای فیلدهای حذف‌شدهٔ هاردکد
    /// (فیلدهای هاردکد به Attributeهای پویا تبدیل شدند)
    /// </summary>
    public static class ActivityReportAttributesSeeder
    {
        public static void SeedActivityReportAttributes(this ModelBuilder modelBuilder)
        {
            var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // ===== ActivityReportType (۹۰۰۱) =====
            modelBuilder.Entity<ActivityReportTypeEntity>().HasData(
                new ActivityReportTypeEntity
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

            // ===== ActivityReportAttributes (فیلدهای هاردکد سابق) =====
            modelBuilder.Entity<ActivityReportAttributeEntity>().HasData(
                // تعداد غذای مصرفی شیفت — سطح گزارش
                new ActivityReportAttributeEntity
                {
                    Id = 10001,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "MealCount",
                    Title = "تعداد غذای مصرفی شیفت",
                    Description = "تعداد وعده غذای مصرفی در طول شیفت",
                    Icon = "🍽️",
                    FieldTypeId = 7111,       // Number
                    DefaultValue = "0",
                    Placeholder = "0",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // تماس‌های تلفنی خارج از ساعت اداری — سطح گزارش
                new ActivityReportAttributeEntity
                {
                    Id = 10002,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "OutsideCalls",
                    Title = "تماس‌های تلفنی خارج از ساعت اداری",
                    Description = "شماره تلفن، نام شخص و موضوع تماس خارج از ساعت اداری",
                    Icon = "📞",
                    FieldTypeId = 7113,       // TextArea
                    Placeholder = "شماره تلفن، نام شخص، موضوع تماس ...",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // میزان تولید — سطح واحد
                new ActivityReportAttributeEntity
                {
                    Id = 10003,
                    RequirementTypeId = 7011, // ReportField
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
                    CreateDate = now
                },
                // نوع سوخت — سطح واحد (Select از خانوادهٔ FuelType)
                new ActivityReportAttributeEntity
                {
                    Id = 10004,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "FuelTypeId",
                    Title = "نوع سوخت",
                    Description = "نوع سوخت مصرفی واحد",
                    Icon = "⛽",
                    FieldTypeId = 7117,       // Select
                    EnumTypeName = "FuelType",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // بخار مشترک — سطح واحد
                new ActivityReportAttributeEntity
                {
                    Id = 10005,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "IsCommonSteamActive",
                    Title = "بخار مشترک فعال",
                    Description = "آیا بخار مشترک فعال است؟",
                    Icon = "♨️",
                    FieldTypeId = 7114,       // Boolean
                    DefaultValue = "false",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // سوت‌بلوئر کوره — فعالیت نگهداری (سطح واحد)
                new ActivityReportAttributeEntity
                {
                    Id = 10006,
                    RequirementTypeId = 7012, // ReportActivity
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
                    CreateDate = now
                },
                // سوت‌بلوئر ایرهیتر — فعالیت نگهداری (سطح واحد)
                new ActivityReportAttributeEntity
                {
                    Id = 10007,
                    RequirementTypeId = 7012, // ReportActivity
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
                    CreateDate = now
                },
                // توضیحات سوت‌بلوئر — فیلد متن بلند (سطح واحد)
                // طبق نکتهٔ ⚠️ مشخصات: ReportField + TextArea (و نه ReportActivity)
                new ActivityReportAttributeEntity
                {
                    Id = 10008,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "SootBlowerNote",
                    Title = "توضیحات سوت‌بلوئر",
                    Description = "زمان اجرا، فشار بخار، نقاط انجام شده، نکات مهم",
                    Icon = "📝",
                    FieldTypeId = 7113,       // TextArea
                    Placeholder = "زمان اجرا، فشار بخار، نقاط انجام شده، نکات مهم ...",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                }
            );

            // توجه: برای جدول انتساب ActivityReportAttributeAssignments عمداً HasData نداریم.
            // دیتابیس واقعی با سِید ناسازگار است: ReportTypeId=1 (نه 9001)، Scopeهای 7213..7216،
            // و Attribute با کلید 10008 وجود ندارد. انتساب‌ها باید در migration از جدول‌های
            // ActivityReportAttributeReportTypes/Scopes و ستون‌های قدیمی backfill شوند، نه از seed.

            // ===== انواع گزارش جدید: چک‌لیست روزانه و لاگ‌شیت شیفت (گام جدید) =====
            modelBuilder.Entity<ActivityReportTypeEntity>().HasData(
                new ActivityReportTypeEntity
                {
                    Id = 9101,
                    TypeKey = "DailyChecklist",
                    Title = "چک‌لیست روزانه",
                    Description = "چک‌لیست بازرسی روزانه تجهیزات (جایگزین موجودیت‌های حذف‌شدهٔ Checklist)",
                    Icon = "✅",
                    DepartmentId = null,
                    RequiresApproval = true,
                    PermissionId = null,
                    IsActive = true,
                    DisplayOrder = 10,
                    CreateDate = now
                },
                new ActivityReportTypeEntity
                {
                    Id = 9102,
                    TypeKey = "ShiftLogsheet",
                    Title = "لاگ‌شیت شیفت",
                    Description = "لاگ‌شیت ثبت پارامترهای شیفت (مصرف سوخت، تولید انرژی، توضیحات)",
                    Icon = "📒",
                    DepartmentId = null,
                    RequiresApproval = false,
                    PermissionId = null,
                    IsActive = true,
                    DisplayOrder = 11,
                    CreateDate = now
                }
            );

            // ===== Attributeهای نمونه برای چک‌لیست روزانه و لاگ‌شیت شیفت =====
            modelBuilder.Entity<ActivityReportAttributeEntity>().HasData(
                // چک‌لیست روزانه — فشار دیگ (Number)
                new ActivityReportAttributeEntity
                {
                    Id = 10101,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "DailyChecklist_BoilerPressure",
                    Title = "فشار دیگ",
                    Description = "فشار بخار دیگ در حالت عادی",
                    Icon = "🔧",
                    FieldTypeId = 7111,       // Number
                    Unit = "bar",
                    DefaultValue = "0",
                    MinValue = 0,
                    MaxValue = 200,
                    Step = 0.1m,
                    Placeholder = "فشار دیگ",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // چک‌لیست روزانه — دمای روغن (Number)
                new ActivityReportAttributeEntity
                {
                    Id = 10102,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "DailyChecklist_OilTemperature",
                    Title = "دمای روغن",
                    Description = "دمای روغن یاتاقان‌ها",
                    Icon = "🌡️",
                    FieldTypeId = 7111,       // Number
                    Unit = "°C",
                    DefaultValue = "0",
                    MinValue = 0,
                    MaxValue = 150,
                    Step = 0.5m,
                    Placeholder = "دمای روغن",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // چک‌لیست روزانه — سطح آب (Number)
                new ActivityReportAttributeEntity
                {
                    Id = 10103,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "DailyChecklist_WaterLevel",
                    Title = "سطح آب",
                    Description = "سطح آب در منبع/دی‌ریتور",
                    Icon = "💧",
                    FieldTypeId = 7111,       // Number
                    Unit = "%",
                    DefaultValue = "0",
                    MinValue = 0,
                    MaxValue = 100,
                    Step = 1,
                    Placeholder = "سطح آب",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // لاگ‌شیت شیفت — مصرف سوخت (Number)
                new ActivityReportAttributeEntity
                {
                    Id = 10104,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "ShiftLogsheet_FuelConsumption",
                    Title = "مصرف سوخت",
                    Description = "مصرف سوخت در طول شیفت",
                    Icon = "⛽",
                    FieldTypeId = 7111,       // Number
                    Unit = "لیتر",
                    DefaultValue = "0",
                    MinValue = 0,
                    Step = 1,
                    Placeholder = "مصرف سوخت",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // لاگ‌شیت شیفت — تولید انرژی (Number)
                new ActivityReportAttributeEntity
                {
                    Id = 10105,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "ShiftLogsheet_EnergyProduction",
                    Title = "تولید انرژی",
                    Description = "انرژی تولیدشده در طول شیفت",
                    Icon = "⚡",
                    FieldTypeId = 7111,       // Number
                    Unit = "MWh",
                    DefaultValue = "0",
                    MinValue = 0,
                    Step = 0.1m,
                    Placeholder = "تولید انرژی",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                },
                // لاگ‌شیت شیفت — توضیحات شیفت (TextArea)
                new ActivityReportAttributeEntity
                {
                    Id = 10106,
                    RequirementTypeId = 7011, // ReportField
                    AttributeKey = "ShiftLogsheet_ShiftNotes",
                    Title = "توضیحات شیفت",
                    Description = "توضیحات و رویدادهای مهم شیفت",
                    Icon = "📝",
                    FieldTypeId = 7113,       // TextArea
                    Placeholder = "توضیحات شیفت ...",
                    RequiresPerformedFlag = false,
                    RequiresNote = false,
                    CreateDate = now
                }
            );

            // ===== انتساب Attributeها به دو نوع گزارش جدید =====
            // برخلاف انتساب‌های backfillشدهٔ قدیمی (ناسازگار با DB)، ردیف‌های زیر کاملاً
            // جدید هستند و با هیچ دادهٔ موجود تداخل ندارند؛ بنابراین HasData امن است.
            modelBuilder.Entity<ActivityReportAttributeAssignmentEntity>().HasData(
                // چک‌لیست روزانه (نوع ۹۱۰۱) — Scope سطح گزارش (۷۲۱۱)
                new ActivityReportAttributeAssignmentEntity
                {
                    Id = 101,
                    AttributeId = 10101,
                    ReportTypeId = 9101,
                    ScopeId = 7211,
                    DisplayGroup = "پارامترهای دیگ",
                    DisplayOrder = 1,
                    IsActive = true,
                    GridCols = 4,
                    GridRows = 1,
                    GridOrder = 1,
                    CreateDate = now
                },
                new ActivityReportAttributeAssignmentEntity
                {
                    Id = 102,
                    AttributeId = 10102,
                    ReportTypeId = 9101,
                    ScopeId = 7211,
                    DisplayGroup = "پارامترهای دیگ",
                    DisplayOrder = 2,
                    IsActive = true,
                    GridCols = 4,
                    GridRows = 1,
                    GridOrder = 2,
                    CreateDate = now
                },
                new ActivityReportAttributeAssignmentEntity
                {
                    Id = 103,
                    AttributeId = 10103,
                    ReportTypeId = 9101,
                    ScopeId = 7211,
                    DisplayGroup = "پارامترهای دیگ",
                    DisplayOrder = 3,
                    IsActive = true,
                    GridCols = 4,
                    GridRows = 1,
                    GridOrder = 3,
                    CreateDate = now
                },
                // لاگ‌شیت شیفت (نوع ۹۱۰۲) — Scope سطح گزارش (۷۲۱۱)
                new ActivityReportAttributeAssignmentEntity
                {
                    Id = 104,
                    AttributeId = 10104,
                    ReportTypeId = 9102,
                    ScopeId = 7211,
                    DisplayGroup = "پارامترهای شیفت",
                    DisplayOrder = 1,
                    IsActive = true,
                    GridCols = 4,
                    GridRows = 1,
                    GridOrder = 1,
                    CreateDate = now
                },
                new ActivityReportAttributeAssignmentEntity
                {
                    Id = 105,
                    AttributeId = 10105,
                    ReportTypeId = 9102,
                    ScopeId = 7211,
                    DisplayGroup = "پارامترهای شیفت",
                    DisplayOrder = 2,
                    IsActive = true,
                    GridCols = 4,
                    GridRows = 1,
                    GridOrder = 2,
                    CreateDate = now
                },
                new ActivityReportAttributeAssignmentEntity
                {
                    Id = 106,
                    AttributeId = 10106,
                    ReportTypeId = 9102,
                    ScopeId = 7211,
                    DisplayGroup = "خلاصه شیفت",
                    DisplayOrder = 3,
                    IsActive = true,
                    GridCols = 6,
                    GridRows = 2,
                    GridOrder = 3,
                    CreateDate = now
                }
            );
        }
    }
}
