// ═══════════════════════════════════════════════════════════════════════════
//  Enums.cs — enumهای «مشترک بین چند انتیتی» (enumهای مختص یک انتیتی کنار همان انتیتی تعریف شده‌اند)
//  تولیدشده از کاتالوگ SystemEnums؛ مقدار هر عضو = Code همان رکورد؛ نوع پایه short (ستون smallint).
//  ⚠️ در پروژه Core.Enums.AssetStatus و Core.Enums.Condition قدیمی (مقادیر = Id) وجود دارد؛ آن‌ها را حذف کنید.
// ═══════════════════════════════════════════════════════════════════════════
using System;

namespace Core.Enums
{

    /// <summary>نوع منبع نتیجه فعالیت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceResultSourceType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceSourceType", Title = "نوع منبع نگهداری")]
    public enum MaintenanceSourceType : short
    {
        [EnumMeta("گزارش فعالیت ها")]
        ActivityReportAttributeValue = 1721,
        [EnumMeta("دستورکار")]
        WorkOrder = 1722,
        [EnumMeta("امانت")]
        Borrow = 1723,
        [EnumMeta("ثبت دستی")]
        ManualEntry = 1724,
    }

    /// <summary>وضعیت دارایی. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «AssetStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("AssetStatus", Title = "وضعیت دارایی", Description = "وضعیت جاری هر دارایی فیزیکی")]
    public enum AssetStatus : short
    {
        [EnumMeta("در حال کار", Description = "قابل استفاده و در دسترس")]
        Available = 120,
        [EnumMeta("امانت", Description = "در اختیار عضو دیگر")]
        CheckedOut = 121,
        [EnumMeta("در دست تعمیر", Description = "در دست تعمیرات")]
        UnderRepair = 122,
        [EnumMeta("گم‌شده", Description = "گم‌شده یا مفقود")]
        Lost = 123,
        [EnumMeta("آسیب‌دیده", Description = "نیاز به تعمیر یا اسقاط")]
        Damaged = 124,
        [EnumMeta("رزرو", Description = "رزرو برای استفاده")]
        Reserved = 125,
        [EnumMeta("منسوخ شده", Description = "بین دو مکان")]
        InTransit = 126,
    }

    /// <summary>شرایط فیزیکی. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «Condition»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("Condition", Title = "شرایط فیزیکی", Description = "کیفیت و سلامت دارایی")]
    public enum Condition : short
    {
        [EnumMeta("نو", Description = "کاملاً نو و استفاده نشده")]
        New = 130,
        [EnumMeta("عالی", Description = "در شرایط عالی با حداقل استفاده")]
        Excellent = 131,
        [EnumMeta("خوب", Description = "در شرایط خوب با استفاده معمولی")]
        Good = 132,
        [EnumMeta("متوسط", Description = "با نشانه‌هایی از فرسودگی")]
        Fair = 133,
        [EnumMeta("ضعیف", Description = "فرسوده و نیاز به تعمیر")]
        Poor = 134,
        [EnumMeta("آسیب‌دیده", Description = "آسیب فیزیکی جدی")]
        Damaged = 135,
        [EnumMeta("منسوخ", Description = "دیگر قابل استفاده نیست")]
        Obsolete = 136,
    }

    /// <summary>نوع ارجاع به جدول ها. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «FK_RefrenceType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("FK_RefrenceType", Title = "نوع ارجاع به جدول ها", Description = "برای ایجاد کلید خارجی مجازی در جدول های عمومی مانند Attachment")]
    public enum ReferenceType : short
    {
        [EnumMeta("جدول کاتالوگ ها")]
        Catalogs = 1671,
        [EnumMeta("جدول دارایی ها")]
        Assets = 1672,
        [EnumMeta("جدول گزارش های بهره برداری")]
        OperationReports = 1673,
        [EnumMeta("جدول فعالیت های نگهداری")]
        MaintenanceActivities = 1674,
        [EnumMeta("HSE")]
        HSE = 1675,   // ⚠️ Code در SystemEnums تکراری بود (1) و به 5 تغییر یافت؛ مهاجرت بر اساس Name است
    }

    /// <summary>نوع مجوز HSE. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «HSEClearanceType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("HSEClearanceType", Title = "نوع مجوز HSE", Description = "کار گرم، کار سرد، فضای بسته و ...")]
    public enum HSEClearanceType : short
    {
        [EnumMeta("کار گرم", Description = "عملیات جرقه‌زا")]
        HotWork = 570,
        [EnumMeta("کار سرد", Description = "عملیات بدون جرقه")]
        ColdWork = 571,
        [EnumMeta("فضای بسته", Description = "ورود به فضای بسته")]
        ConfinedSpace = 572,
        [EnumMeta("کار در ارتفاع", Description = "کار در ارتفاع بیش از ? متر")]
        WorkingAtHeight = 573,
    }

    /// <summary>اهمیت نگهداری. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceCriticality»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceCriticality", Title = "اهمیت نگهداری")]
    public enum MaintenanceCriticality : short
    {
        [EnumMeta("بحرانی", Color = "#dc3545")]
        Critical = 1,
        [EnumMeta("مهم", Color = "#fd7e14")]
        Important = 2,
        [EnumMeta("عادی", Color = "#28a745")]
        Normal = 3,
        [EnumMeta("کم", Color = "#6c757d")]
        Low = 4,
    }

    /// <summary>نوع عضو. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MemberType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MemberType", Title = "نوع عضو", Description = "دسته‌بندی اعضای کتابخانه/پرسنل")]
    public enum MemberType : short
    {
        [EnumMeta("کارمند", Description = "کارمند سازمان")]
        Employee = 140,
        [EnumMeta("دانشجو", Description = "دانشجوی دانشگاه")]
        Student = 141,
        [EnumMeta("استاد", Description = "عضو هیئت علمی")]
        Faculty = 142,
        [EnumMeta("خارجی", Description = "کاربر خارج از سازمان")]
        External = 143,
    }

    /// <summary>روش اطلاع‌رسانی. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «NotificationMethod»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("NotificationMethod", Title = "روش اطلاع‌رسانی", Description = "ایمیل، پیامک، درون برنامه‌ای")]
    public enum NotificationMethod : short
    {
        [EnumMeta("ایمیل", Description = "ارسال از طریق ایمیل")]
        Email = 220,
        [EnumMeta("پیامک", Description = "ارسال پیام کوتاه")]
        SMS = 221,
        [EnumMeta("درون برنامه‌ای", Description = "اعلان درون برنامه")]
        InApp = 222,
    }

    /// <summary>اولویت درخواست. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «RequisitionPriority»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("RequisitionPriority", Title = "اولویت درخواست", Description = "کم، متوسط، بالا، فوری")]
    public enum RequisitionPriority : short
    {
        [EnumMeta("کم", Description = "اولویت پایین")]
        Low = 390,
        [EnumMeta("متوسط", Description = "اولویت متوسط")]
        Medium = 391,
        [EnumMeta("بالا", Description = "اولویت بالا")]
        High = 392,
        [EnumMeta("فوری", Description = "اولویت فوری")]
        Urgent = 393,
    }

    /// <summary>اولویت تیکت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «TicketPriority»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("TicketPriority", Title = "اولویت تیکت", Description = "کم، متوسط، بالا، بحرانی")]
    public enum TicketPriority : short
    {
        [EnumMeta("کم", Description = "اولویت پایین")]
        Low = 340,
        [EnumMeta("متوسط", Description = "اولویت متوسط")]
        Medium = 341,
        [EnumMeta("بالا", Description = "اولویت بالا")]
        High = 342,
        [EnumMeta("بحرانی", Description = "اولویت بحرانی")]
        Critical = 343,
    }

    /// <summary>نوع اقدام گردش کار. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «WorkflowActionType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("WorkflowActionType", Title = "نوع اقدام گردش کار", Description = "تأیید، رد، بازگشت، واگذاری و ...")]
    public enum WorkflowActionType : short
    {
        [EnumMeta("تأیید", Description = "تأیید شده")]
        Approved = 540,
        [EnumMeta("رد", Description = "رد شده")]
        Rejected = 541,
        [EnumMeta("بازگشت", Description = "بازگشت برای اصلاح")]
        Returned = 542,
        [EnumMeta("واگذار", Description = "واگذار به دیگر")]
        Delegated = 543,
        [EnumMeta("نظر", Description = "ثبت نظر")]
        Comment = 544,
        [EnumMeta("درخواست اطلاعات", Description = "درخواست اطلاعات تکمیلی")]
        RequestInfo = 545,
    }

}