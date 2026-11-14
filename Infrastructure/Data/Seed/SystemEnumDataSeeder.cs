using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Seed
{
    /// <summary>
    /// سیدر جامع SystemEnums — تمام خانواده‌ها (ریشه + فرزندان) مطابق داده‌ی SQL فعلی دیتابیس.
    /// idempotent: اگر ریشهٔ خانواده در دیتابیس موجود باشد، کل خانواده رد می‌شود.
    /// </summary>
    public static class SystemEnumDataSeeder
    {
        private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static async Task SeedAsync(AppDbContext context)
        {
            var existingRoots = await context.SystemEnums
                .Where(e => e.ParentId == null)
                .Select(e => e.Name)
                .ToListAsync();

            var families = BuildFamilies();
            var toInsert = new List<SystemEnumEntity>();

            foreach (var (rootName, entities) in families)
                if (!existingRoots.Contains(rootName))
                    toInsert.AddRange(entities);

            if (toInsert.Count == 0) return;

            // ⭐ استفاده از تراکنش صریح برای باز نگه داشتن اتصال (Connection)
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                // ۱. فعال‌سازی IDENTITY_INSERT
                await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [SystemEnums] ON;");

                // ۲. افزودن رکوردها و ذخیره در دیتابیس
                context.SystemEnums.AddRange(toInsert);
                await context.SaveChangesAsync();

                // ۳. غیرفعال‌سازی IDENTITY_INSERT
                await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [SystemEnums] OFF;");

                // ۴. تایید تراکنش
                await transaction.CommitAsync();
            }
            catch
            {
                // در صورت خطا، تراکنش Rollback شده و تغییرات اعمال نمی‌شوند
                await transaction.RollbackAsync();
                throw;
            }
        }

        private static Dictionary<string, List<SystemEnumEntity>> BuildFamilies() => new()
        {
            ["EntryType"] = new()
            {
                E(1, null, 1, "EntryType", "نوع ورودی", 1, "دسته‌بندی اصلی آیتم‌های کاتالوگ"),
                E(1000, 1, 1, "Materials", "کالاهای انبار", 1, "مواد خام و اولیه تولید"),
                E(1001, 1, 2, "GenerationAssets", "تجهیزات تولید", 2, "تجهیزات"),
                E(1002, 1, 4, "OrganizationAssets", "اموال سازمانی", 3, "اموال"),
                E(1003, 1, 8, "Tools", "ابزار کار", 4, "ابزارمندی"),
                E(1004, 1, 16, "Documents", "مستندات", 5, "اسناد سازمانی"),
            },
            ["CirculationMode"] = new()
            {
                E(2, null, 2, "CirculationMode", "حالت گردش", 2, "مشخص می‌کند کالا مصرفی، برگشت‌پذیر یا مرجع است"),
                E(1010, 2, 110, "Consumable", "مصرفی", 1),
                E(1011, 2, 111, "Returnable", "برگشت‌پذیر", 2),
                E(1012, 2, 112, "ReferenceOnly", "مرجع", 3),
            },
            ["AssetStatus"] = new()
            {
                E(3, null, 3, "AssetStatus", "وضعیت دارایی", 3, "وضعیت جاری هر دارایی فیزیکی"),
                E(1020, 3, 120, "Available", "در حال کار", 1, "قابل استفاده و در دسترس"),
                E(1021, 3, 121, "CheckedOut", "امانت", 2, "در اختیار عضو دیگر"),
                E(1022, 3, 122, "UnderRepair", "در دست تعمیر", 3, "در دست تعمیرات"),
                E(1023, 3, 123, "Lost", "گم‌شده", 4, "گم‌شده یا مفقود"),
                E(1024, 3, 124, "Damaged", "آسیب‌دیده", 5, "نیاز به تعمیر یا اسقاط"),
                E(1025, 3, 125, "Reserved", "رزرو", 6, "رزرو برای استفاده"),
                E(1026, 3, 126, "InTransit", "منسوخ شده", 7, "بین دو مکان"),
                E(1751, 1020, 1, "InUsed", "در حال کار", 1),
                E(1752, 1020, 2, "Reserved", "رزرو", 2),
                E(1753, 1020, 3, "InRepair", "در دست تعمیر", 3),
                E(1761, 1021, 1, "Exist", "موجود", 1),
                E(1762, 1021, 2, "Loan", "امانت", 2),
                E(1763, 1021, 3, "Lost", "گم شده", 3),
            },
            ["Condition"] = new()
            {
                E(4, null, 4, "Condition", "شرایط فیزیکی", 4, "کیفیت و سلامت دارایی"),
                E(1030, 4, 130, "New", "نو", 1),
                E(1031, 4, 131, "Excellent", "عالی", 2),
                E(1032, 4, 132, "Good", "خوب", 3),
                E(1033, 4, 133, "Fair", "متوسط", 4),
                E(1034, 4, 134, "Poor", "ضعیف", 5),
                E(1035, 4, 135, "Damaged", "آسیب‌دیده", 6),
                E(1036, 4, 136, "Obsolete", "منسوخ", 7),
            },
            ["MemberType"] = new()
            {
                E(5, null, 5, "MemberType", "نوع عضو", 5),
                E(1040, 5, 140, "Employee", "کارمند", 1),
                E(1041, 5, 141, "Student", "دانشجو", 2),
                E(1042, 5, 142, "Faculty", "استاد", 3),
                E(1043, 5, 143, "External", "خارجی", 4),
            },
            ["MemberStatus"] = new()
            {
                E(6, null, 6, "MemberStatus", "وضعیت عضو", 6),
                E(1050, 6, 150, "Active", "فعال", 1),
                E(1051, 6, 151, "Blocked", "مسدود", 2),
                E(1052, 6, 152, "Suspended", "تعلیق", 3),
            },
            ["TransactionType"] = new()
            {
                E(7, null, 7, "TransactionType", "نوع تراکنش", 7),
                E(1060, 7, 160, "CheckOut", "امانت", 1),
                E(1061, 7, 161, "CheckIn", "بازگشت", 2),
                E(1062, 7, 162, "Renewal", "تمدید", 3),
                E(1063, 7, 163, "Transfer", "انتقال", 4),
            },
            ["TransactionStatus"] = new()
            {
                E(8, null, 8, "TransactionStatus", "وضعیت تراکنش", 8),
                E(1070, 8, 170, "Active", "فعال", 1),
                E(1071, 8, 171, "Returned", "بازگشت داده شده", 2),
                E(1072, 8, 172, "Renewed", "تمدید شده", 3),
            },
            ["ReservationStatus"] = new()
            {
                E(9, null, 9, "ReservationStatus", "وضعیت رزرو", 9),
                E(1080, 9, 180, "Pending", "در انتظار", 1),
                E(1081, 9, 181, "ReadyForPickup", "آماده تحویل", 2),
                E(1082, 9, 182, "Cancelled", "لغو‌شده", 3),
                E(1083, 9, 183, "Fulfilled", "تکمیل‌شده", 4),
            },
            ["FineType"] = new()
            {
                E(10, null, 10, "FineType", "نوع جریمه", 10),
                E(1090, 10, 190, "Overdue", "دیرکرد", 1),
                E(1091, 10, 191, "Damage", "خسارت", 2),
                E(1092, 10, 192, "Lost", "گم‌شدگی", 3),
                E(1093, 10, 193, "Processing", "پردازش", 4),
            },
            ["MaintenanceType"] = new()
            {
                E(11, null, 11, "MaintenanceType", "نوع نگهداری", 11),
                E(1100, 11, 200, "Preventive", "پیشگیرانه", 1),
                E(1101, 11, 201, "Corrective", "اصلاحی", 2),
                E(1102, 11, 202, "Service", "سرویس", 3),
                E(1103, 11, 203, "Calibration", "کالیبراسیون", 4),
                E(1104, 11, 204, "Cleaning", "نظافت", 5),
            },
            ["MaintenanceStatus"] = new()
            {
                E(12, null, 12, "MaintenanceStatus", "وضعیت نگهداری", 12),
                E(1110, 12, 210, "Scheduled", "برنامه‌ریزی‌شده", 1),
                E(1111, 12, 211, "InProgress", "در حال انجام", 2),
                E(1112, 12, 212, "Completed", "تکمیل‌شده", 3),
                E(1113, 12, 213, "Cancelled", "لغو‌شده", 4),
            },
            ["NotificationMethod"] = new()
            {
                E(13, null, 13, "NotificationMethod", "روش اطلاع‌رسانی", 13),
                E(1120, 13, 220, "Email", "ایمیل", 1),
                E(1121, 13, 221, "SMS", "پیامک", 2),
                E(1122, 13, 222, "InApp", "درون برنامه‌ای", 3),
            },
            ["DocumentStatus"] = new()
            {
                E(14, null, 14, "DocumentStatus", "وضعیت سند", 14),
                E(1130, 14, 230, "Draft", "پیش‌نویس", 1),
                E(1131, 14, 231, "Approved", "تأییدشده", 2),
                E(1132, 14, 232, "Rejected", "ردشده", 3),
                E(1133, 14, 233, "Closed", "بسته‌شده", 4),
            },
            ["StockDocumentType"] = new()
            {
                E(15, null, 15, "StockDocumentType", "نوع سند انبار", 15),
                E(1140, 15, 240, "Receipt", "رسید", 1),
                E(1141, 15, 241, "Issue", "حواله", 2),
                E(1142, 15, 242, "Transfer", "انتقال", 3),
                E(1143, 15, 243, "Adjustment", "تعدیل", 4),
                E(1144, 15, 244, "OpeningBalance", "موجودی اولیه", 5),
                E(1145, 15, 245, "SubStoreReceipt", "رسید انبارک", 6),
                E(1146, 15, 246, "SubStoreIssue", "حواله انبارک", 7),
                E(1147, 15, 247, "ConsignmentReceipt", "رسید امانی", 8),
                E(1148, 15, 248, "ConsignmentReturn", "بازگشت امانی", 9),
            },
            ["WarehouseType"] = new()
            {
                E(16, null, 16, "WarehouseType", "نوع انبار", 16),
                E(1150, 16, 250, "Main", "اصلی", 1),
                E(1151, 16, 251, "Consignment", "امانی", 2),
                E(1152, 16, 252, "SubStore", "انبارک", 3),
            },
            ["LocationType"] = new()
            {
                E(17, null, 17, "LocationType", "نوع مکان", 17),
                E(1160, 17, 260, "Zone", "منطقه", 1),
                E(1161, 17, 261, "Aisle", "راهرو", 2),
                E(1162, 17, 262, "Rack", "قفسه", 3),
                E(1163, 17, 263, "Shelf", "شلف", 4),
                E(1164, 17, 264, "Bin", "جایگاه", 5),
                E(1165, 17, 265, "Floor", "کف", 6),
            },
            ["InventoryCountType"] = new()
            {
                E(18, null, 18, "InventoryCountType", "نوع شمارش موجودی", 18),
                E(1170, 18, 270, "Periodic", "دوره‌ای", 1),
                E(1171, 18, 271, "Cycle", "چرخشی", 2),
                E(1172, 18, 272, "Random", "تصادفی", 3),
            },
            ["InventoryCountStatus"] = new()
            {
                E(19, null, 19, "InventoryCountStatus", "وضعیت شمارش", 19),
                E(1180, 19, 280, "Planned", "برنامه‌ریزی", 1),
                E(1181, 19, 281, "InProgress", "در حال اجرا", 2),
                E(1182, 19, 282, "Completed", "تکمیل", 3),
                E(1183, 19, 283, "Verified", "تأیید", 4),
                E(1184, 19, 284, "Cancelled", "لغو", 5),
            },
            ["VarianceResolution"] = new()
            {
                E(20, null, 20, "VarianceResolution", "روش برخورد با اختلاف", 20),
                E(1190, 20, 290, "Adjust", "تعدیل", 1),
                E(1191, 20, 291, "Investigate", "بررسی", 2),
                E(1192, 20, 292, "Accept", "پذیرش", 3),
            },
            ["AdjustmentType"] = new()
            {
                E(21, null, 21, "AdjustmentType", "نوع تعدیل", 21),
                E(1200, 21, 300, "Increase", "افزایش", 1),
                E(1201, 21, 301, "Decrease", "کاهش", 2),
            },
            ["AdjustmentReason"] = new()
            {
                E(22, null, 22, "AdjustmentReason", "دلیل تعدیل", 22),
                E(1210, 22, 310, "InventoryCount", "شمارش موجودی", 1),
                E(1211, 22, 311, "Damage", "خرابی", 2),
                E(1212, 22, 312, "Return", "برگشت", 3),
                E(1213, 22, 313, "Expiry", "انقضا", 4),
                E(1214, 22, 314, "Other", "سایر", 5),
            },
            ["AttributeDataType"] = new()
            {
                E(23, null, 23, "AttributeDataType", "نوع داده ویژگی", 23),
                E(1220, 23, 320, "Text", "متن", 1),
                E(1221, 23, 321, "Number", "عدد", 2),
                E(1222, 23, 322, "Boolean", "بولی", 3),
                E(1223, 23, 323, "Date", "تاریخ", 4),
                E(1224, 23, 324, "List", "لیست", 5),
                E(1225, 23, 325, "JSON", "JSON", 6),
            },
            ["TicketCategory"] = new()
            {
                E(24, null, 24, "TicketCategory", "دسته‌بندی تیکت", 24),
                E(1230, 24, 330, "General", "عمومی", 1),
                E(1231, 24, 331, "Fault", "خرابی", 2),
                E(1232, 24, 332, "ServiceRequest", "درخواست خدمات", 3),
                E(1233, 24, 333, "Incident", "حادثه", 4),
            },
            ["TicketPriority"] = new()
            {
                E(25, null, 25, "TicketPriority", "اولویت تیکت", 25),
                E(1240, 25, 340, "Low", "کم", 1),
                E(1241, 25, 341, "Medium", "متوسط", 2),
                E(1242, 25, 342, "High", "بالا", 3),
                E(1243, 25, 343, "Critical", "بحرانی", 4),
            },
            ["TicketStatus"] = new()
            {
                E(26, null, 26, "TicketStatus", "وضعیت تیکت", 26),
                E(1250, 26, 350, "New", "جدید", 1),
                E(1251, 26, 351, "Reviewing", "در حال بررسی", 2),
                E(1252, 26, 352, "Assigned", "تخصیص‌یافته", 3),
                E(1253, 26, 353, "InProgress", "در حال انجام", 4),
                E(1254, 26, 354, "Resolved", "حل‌شده", 5),
                E(1255, 26, 355, "Closed", "بسته‌شده", 6),
            },
            ["WorkOrderStatus"] = new()
            {
                E(27, null, 27, "WorkOrderStatus", "وضعیت دستور کار", 27),
                E(1260, 27, 360, "Planned", "برنامه‌ریزی‌شده", 1),
                E(1261, 27, 361, "InProgress", "در حال انجام", 2),
                E(1262, 27, 362, "OnHold", "در انتظار", 3),
                E(1263, 27, 363, "Completed", "تکمیل‌شده", 4),
                E(1264, 27, 364, "Cancelled", "لغو‌شده", 5),
            },
            ["WorkOrderTaskStatus"] = new()
            {
                E(28, null, 28, "WorkOrderTaskStatus", "وضعیت تسک", 28),
                E(1270, 28, 370, "Pending", "در انتظار", 1),
                E(1271, 28, 371, "InProgress", "در حال انجام", 2),
                E(1272, 28, 372, "Completed", "تکمیل‌شده", 3),
                E(1273, 28, 373, "Cancelled", "لغو‌شده", 4),
            },
            ["RequisitionStatus"] = new()
            {
                E(29, null, 29, "RequisitionStatus", "وضعیت درخواست کالا", 29),
                E(1280, 29, 380, "Draft", "پیش‌نویس", 1),
                E(1281, 29, 381, "Approved", "تأیید", 2),
                E(1282, 29, 382, "Allocated", "تخصیص‌یافته", 3),
                E(1283, 29, 383, "Issued", "صادرشده", 4),
                E(1284, 29, 384, "Cancelled", "لغو", 5),
            },
            ["RequisitionPriority"] = new()
            {
                E(30, null, 30, "RequisitionPriority", "اولویت درخواست", 30),
                E(1290, 30, 390, "Low", "کم", 1),
                E(1291, 30, 391, "Medium", "متوسط", 2),
                E(1292, 30, 392, "High", "بالا", 3),
                E(1293, 30, 393, "Urgent", "فوری", 4),
            },
            ["PurchaseRequisitionStatus"] = new()
            {
                E(31, null, 31, "PurchaseRequisitionStatus", "وضعیت درخواست خرید", 31),
                E(1300, 31, 400, "Draft", "پیش‌نویس", 1),
                E(1301, 31, 401, "Approved", "تأیید", 2),
                E(1302, 31, 402, "Purchased", "خریداری‌شده", 3),
                E(1303, 31, 403, "Cancelled", "لغو", 4),
            },
            ["PurchaseRequisitionPurpose"] = new()
            {
                E(32, null, 32, "PurchaseRequisitionPurpose", "هدف درخواست خرید", 32),
                E(1310, 32, 410, "Restock", "شارژ انبار", 1),
                E(1311, 32, 411, "FulfillRequisition", "تأمین درخواست کالا", 2),
            },
            ["AssetTaggingStatus"] = new()
            {
                E(33, null, 33, "AssetTaggingStatus", "وضعیت پلاک", 33),
                E(1320, 33, 420, "Pending", "در انتظار", 1),
                E(1321, 33, 421, "Tagged", "پلاک‌گذاری‌شده", 2),
                E(1322, 33, 422, "Verified", "تأیید", 3),
            },
            ["ScheduleType"] = new()
            {
                E(34, null, 34, "ScheduleType", "نوع زمان‌بندی", 34),
                E(1330, 34, 430, "FixedDate", "تاریخ ثابت", 1),
                E(1331, 34, 431, "PeriodicDays", "دوره‌ای بر حسب روز", 2),
                E(1332, 34, 432, "OperatingHours", "ساعت کارکرد", 3),
                E(1333, 34, 433, "OperatingCycles", "سیکل کارکرد", 4),
            },
            ["ScheduleInstanceStatus"] = new()
            {
                E(35, null, 35, "ScheduleInstanceStatus", "وضعیت نمونه سرویس", 35),
                E(1340, 35, 440, "Scheduled", "برنامه‌ریزی‌شده", 1),
                E(1341, 35, 441, "InProgress", "در حال انجام", 2),
                E(1342, 35, 442, "Completed", "تکمیل‌شده", 3),
                E(1343, 35, 443, "Cancelled", "لغو‌شده", 4),
            },
            ["SkillLevel"] = new()
            {
                E(36, null, 36, "SkillLevel", "سطح مهارت", 36),
                E(1350, 36, 450, "Beginner", "مبتدی", 1),
                E(1351, 36, 451, "Intermediate", "متوسط", 2),
                E(1352, 36, 452, "Advanced", "پیشرفته", 3),
                E(1353, 36, 453, "Expert", "خبره", 4),
            },
            ["WorkOrderReason"] = new()
            {
                E(37, null, 37, "WorkOrderReason", "دلیل صدور دستور کار", 37),
                E(1360, 37, 460, "Failure", "خرابی", 1),
                E(1361, 37, 461, "UserRequest", "درخواست کاربر", 2),
                E(1362, 37, 462, "PreventiveMaintenance", "سرویس دوره‌ای", 3),
                E(1363, 37, 463, "Inspection", "بازرسی", 4),
                E(1364, 37, 464, "Other", "سایر", 5),
            },
            ["FuelType"] = new()
            {
                E(38, null, 38, "FuelType", "نوع سوخت", 38),
                E(1370, 38, 470, "Gas", "گاز", 1),
                E(1371, 38, 471, "Mazut", "مازوت", 2),
                E(1372, 38, 472, "Mixed", "ترکیبی", 3),
            },
            ["OperationShift"] = new()
            {
                E(39, null, 39, "OperationShift", "نوع شیفت", 39),
                E(1380, 39, 480, "A", "شیفت A", 1),
                E(1381, 39, 481, "B", "شیفت B", 2),
                E(1382, 39, 482, "C", "شیفت C", 3),
                E(1383, 39, 483, "D", "شیفت D", 4),
                E(1384, 39, 484, "E", "شیفت E", 5),
            },
            ["EquipmentStatus"] = new()
            {
                E(40, null, 40, "EquipmentStatus", "وضعیت تجهیز", 40),
                E(1390, 40, 490, "Running", "در حال کار", 1),
                E(1391, 40, 491, "Reserve", "رزرو", 2),
                E(1392, 40, 492, "UnderRepair", "درحال تعمیر", 3),
            },
            ["VisitType"] = new()
            {
                E(41, null, 41, "VisitType", "نوع بازدید", 41),
                E(1400, 41, 500, "ACC", "ACC", 1),
                E(1401, 41, 501, "VentDrain", "ونت و درین", 2),
                E(1402, 41, 3, "Fuel", "بازدید از مخزن های سوخت", 3),
            },
            ["SootBlowerArea"] = new()
            {
                E(42, null, 42, "SootBlowerArea", "ناحیه سوت‌بلوئر", 42),
                E(1410, 42, 510, "Furnace", "کوره", 1),
                E(1411, 42, 511, "AirHeater", "ایرهیتر", 2),
            },
            ["TagType"] = new()
            {
                E(43, null, 43, "TagType", "نوع برچسب", 43),
                E(1420, 43, 520, "AssetTag", "پلاک اموال", 1),
                E(1421, 43, 521, "AKS", "کد AKS", 2),
                E(1422, 43, 522, "Barcode", "بارکد", 3),
                E(1423, 43, 523, "RFID", "RFID", 4),
            },
            ["CostCenterType"] = new()
            {
                E(44, null, 44, "CostCenterType", "نوع مرکز هزینه", 44),
                E(1430, 44, 530, "Department", "دپارتمان", 1),
                E(1431, 44, 531, "Project", "پروژه", 2),
                E(1432, 44, 532, "Unit", "واحد", 3),
            },
            ["WorkflowActionType"] = new()
            {
                E(45, null, 45, "WorkflowActionType", "نوع اقدام گردش کار", 45),
                E(1440, 45, 540, "Approved", "تأیید", 1),
                E(1441, 45, 541, "Rejected", "رد", 2),
                E(1442, 45, 542, "Returned", "بازگشت", 3),
                E(1443, 45, 543, "Delegated", "واگذار", 4),
                E(1444, 45, 544, "Comment", "نظر", 5),
                E(1445, 45, 545, "RequestInfo", "درخواست اطلاعات", 6),
            },
            ["WorkflowInstanceStatus"] = new()
            {
                E(46, null, 46, "WorkflowInstanceStatus", "وضعیت نمونه گردش کار", 46),
                E(1450, 46, 550, "Running", "در حال اجرا", 1),
                E(1451, 46, 551, "Completed", "تکمیل", 2),
                E(1452, 46, 552, "Cancelled", "لغو", 3),
            },
            ["WorkflowTaskStatus"] = new()
            {
                E(47, null, 47, "WorkflowTaskStatus", "وضعیت تسک گردش کار", 47),
                E(1460, 47, 560, "Pending", "در انتظار", 1),
                E(1461, 47, 561, "InProgress", "در حال انجام", 2),
                E(1462, 47, 562, "Completed", "تکمیل", 3),
                E(1463, 47, 563, "Skipped", "رد شده", 4),
                E(1464, 47, 564, "Cancelled", "لغو", 5),
            },
            ["HSEClearanceType"] = new()
            {
                E(48, null, 48, "HSEClearanceType", "نوع مجوز HSE", 48),
                E(1470, 48, 570, "HotWork", "کار گرم", 1),
                E(1471, 48, 571, "ColdWork", "کار سرد", 2),
                E(1472, 48, 572, "ConfinedSpace", "فضای بسته", 3),
                E(1473, 48, 573, "WorkingAtHeight", "کار در ارتفاع", 4),
            },
            ["HSEClearanceStatus"] = new()
            {
                E(49, null, 49, "HSEClearanceStatus", "وضعیت مجوز HSE", 49),
                E(1480, 49, 580, "Requested", "درخواست", 1),
                E(1481, 49, 581, "Approved", "تأیید", 2),
                E(1482, 49, 582, "Rejected", "رد", 3),
                E(1483, 49, 583, "Cancelled", "لغو", 4),
                E(1484, 49, 584, "NotRequired", "نیاز نیست", 5),
            },
            ["DocumentType"] = new()
            {
                E(50, null, 50, "DocumentType", "نوع سند", 50),
                E(1490, 50, 590, "Ticket", "تیکت", 1),
                E(1491, 50, 591, "WorkOrder", "دستور کار", 2),
                E(1492, 50, 592, "MaterialRequisition", "درخواست کالا", 3),
                E(1493, 50, 593, "PurchaseRequisition", "درخواست خرید", 4),
                E(1494, 50, 594, "ActivityReport", "گزارش عملیاتی", 5),
            },
            ["AuthenticationType"] = new()
            {
                E(51, null, 51, "AuthenticationType", "نحوه احراز هویت", 51),
                E(1500, 51, 1, "Database", "دیتابیس", 1),
                E(1501, 51, 2, "LDAP", "اکتیو دایرکتوری", 2),
            },
            ["OperationReportAttributeTypes"] = new()
            {
                E(52, null, 52, "OperationReportAttributeTypes", "انواع ویژگی‌های گزارش روزانه بهره‌برداری", 52),
                E(1510, 52, 1, "AssetStatusList", "لیست دارایی‌ها", 1),
                E(1511, 52, 2, "VisitList", "لیست بازدیدها", 2),
            },
            ["AssetAllowedStatus01"] = new()
            {
                E(53, null, 53, "AssetAllowedStatus01", "وضعیت‌های مجاز دارایی‌ها-حالت اول", 53),
                E(1520, 53, 1, "Working", "در حال کار", 1),
                E(1521, 53, 2, "Reserved", "رزرو", 2),
                E(1522, 53, 3, "UderRepair", "در حال تعمیر", 3),
            },
            ["AssetAllowedStatus02"] = new()
            {
                E(54, null, 54, "AssetAllowedStatus02", "وضعیت‌های مجاز دارایی‌ها-حالت دوم", 54),
                E(1530, 54, 1, "OneAndTwo", "یک و دو", 1),
                E(1531, 54, 2, "OneAndThree", "یک و سه", 2),
                E(1532, 54, 3, "TwoAnThree", "دو و سه", 3),
            },
            ["AssetAllowedStatus03"] = new()
            {
                E(55, null, 55, "AssetAllowedStatus03", "وضعیت‌های مجاز دارایی‌ها-حالت سوم", 55),
                E(1540, 55, 1, "OneAndTwo", "نو", 1),
                E(1541, 55, 2, "OneAndThree", "مستعمل", 2),
                E(1542, 55, 3, "TwoAnThree", "اسقاط", 3),
            },
            ["AssetAllowedStatus04"] = new()
            {
                E(56, null, 56, "AssetAllowedStatus04", "وضعیت‌های مجاز دارایی‌ها-حالت چهارم", 56),
            },
            ["AssetAllowedStatus05"] = new()
            {
                E(57, null, 57, "AssetAllowedStatus05", "وضعیت‌های مجاز دارایی‌ها-حالت پنجم", 57),
            },
            ["ShiftType"] = new()
            {
                E(58, null, 58, "ShiftType", "نوع شیفت", 58),
                E(1660, 58, 1, "DayShift", "روزکار", 1),
                E(1661, 58, 2, "AfternoonShift", "عصرکار", 2),
                E(1662, 58, 3, "NightShift", "شب کار", 3),
            },
            ["PermitType"] = new()
            {
                E(59, null, 1, "PermitType", "نوع پرمیت", 500),
                E(1550, 59, 1, "HotWork", "پرمیت کار گرم", 1),
                E(1551, 59, 2, "ColdWork", "پرمیت کار سرد", 2),
                E(1552, 59, 3, "ConfinedSpace", "ورود به فضای بسته", 3),
                E(1553, 59, 4, "WorkingAtHeight", "کار در ارتفاع", 4),
                E(1554, 59, 5, "ElectricalIsolation", "ایزوله الکتریکی", 5),
                E(1555, 59, 6, "Radiography", "پرتونگاری صنعتی", 6),
                E(1556, 59, 7, "Excavation", "حفاری", 7),
                E(1557, 59, 8, "Lifting", "باربرداری", 8),
            },
            ["RiskLevel"] = new()
            {
                E(60, null, 1, "RiskLevel", "سطح ریسک", 501),
                E(1560, 60, 1, "Low", "کم", 1, null, "#28a745"),
                E(1561, 60, 2, "Medium", "متوسط", 2, null, "#ffc107"),
                E(1562, 60, 3, "High", "بالا", 3, null, "#fd7e14"),
                E(1563, 60, 4, "Critical", "بحرانی", 4, null, "#dc3545"),
            },
            ["IsolationType"] = new()
            {
                E(61, null, 1, "IsolationType", "نوع ایزولاسیون", 502),
                E(1570, 61, 1, "Electrical", "ایزوله الکتریکی", 1),
                E(1571, 61, 2, "Mechanical", "ایزوله مکانیکی", 2),
                E(1572, 61, 3, "Process", "ایزوله فرآیندی", 3),
            },
            ["IsolationStatus"] = new()
            {
                E(62, null, 1, "IsolationStatus", "وضعیت ایزولاسیون", 503),
                E(1580, 62, 1, "Requested", "درخواست‌شده", 1),
                E(1581, 62, 2, "Applied", "اعمال‌شده", 2),
                E(1582, 62, 3, "Verified", "تأییدشده", 3),
                E(1583, 62, 4, "Removed", "رفع‌شده", 4),
            },
            ["GasTestType"] = new()
            {
                E(63, null, 1, "GasTestType", "نوع تست گاز", 504),
                E(1590, 63, 1, "O2", "اکسیژن", 1),
                E(1591, 63, 2, "LEL", "حد پایین انفجار", 2),
                E(1592, 63, 3, "H2S", "سولفید هیدروژن", 3),
                E(1593, 63, 4, "CO", "مونوکسید کربن", 4),
            },
            ["MaintenanceActivityType"] = new()
            {
                E(64, null, 1, "MaintenanceActivityType", "نوع فعالیت نگهداری", 505),
                E(1600, 64, 1, "PM", "نگهداری پیشگیرانه", 1),
                E(1601, 64, 2, "CBM", "نگهداری مبتنی بر وضعیت", 2),
                E(1602, 64, 3, "Inspection", "بازرسی", 3),
                E(1603, 64, 4, "Overhaul", "اورهال", 4),
                E(1604, 64, 5, "Calibration", "کالیبراسیون", 5),
                E(1605, 64, 6, "Predictive", "پیشگویانه", 6),
            },
            ["MaintenanceTriggerType"] = new()
            {
                E(65, null, 1, "MaintenanceTriggerType", "نوع محرک نگهداری", 506),
                E(1610, 65, 1, "Time", "زمانی", 1),
                E(1611, 65, 2, "OperatingHours", "ساعت کارکرد", 2),
                E(1612, 65, 3, "Cycles", "تعداد سیکل", 3),
                E(1613, 65, 4, "Condition", "شرطی", 4),
                E(1614, 65, 5, "Event", "رویدادی", 5),
            },
            ["MaintenanceCriticality"] = new()
            {
                E(66, null, 1, "MaintenanceCriticality", "اهمیت نگهداری", 507),
                E(1620, 66, 1, "Critical", "بحرانی", 1, null, "#dc3545"),
                E(1621, 66, 2, "Important", "مهم", 2, null, "#fd7e14"),
                E(1622, 66, 3, "Normal", "عادی", 3, null, "#28a745"),
                E(1623, 66, 4, "Low", "کم", 4, null, "#6c757d"),
            },
            ["MaintenanceExecutionLevel"] = new()
            {
                E(67, null, 1, "MaintenanceExecutionLevel", "سطح اجرای نگهداری", 508),
                E(1630, 67, 1, "Operator", "اپراتور", 1),
                E(1631, 67, 2, "Technician", "تکنسین", 2),
                E(1632, 67, 3, "Specialist", "متخصص", 3),
                E(1633, 67, 4, "OEM", "سازنده", 4),
            },
            ["MaintenanceTaskType"] = new()
            {
                E(68, null, 1, "MaintenanceTaskType", "نوع کار اجرایی", 509),
                E(1640, 68, 1, "VisualInspection", "بازرسی بصری", 1),
                E(1641, 68, 2, "OilChange", "تعویض روغن", 2),
                E(1642, 68, 3, "Greasing", "روغن‌کاری", 3),
                E(1643, 68, 4, "Cleaning", "تمیزکاری", 4),
                E(1644, 68, 5, "FilterReplacement", "تعویض فیلتر", 5),
                E(1645, 68, 6, "BeltReplacement", "تعویض تسمه", 6),
                E(1646, 68, 7, "Calibration", "کالیبراسیون", 7),
                E(1647, 68, 8, "Alignment", "بالانس و تراز", 8),
                E(1648, 68, 9, "Tightening", "سفت‌کاری", 9),
                E(1649, 68, 10, "LeakTest", "تست نشتی", 10),
                E(1650, 68, 11, "Sampling", "نمونه‌برداری", 11),
                E(1651, 68, 12, "Overhaul", "اورهال", 12),
            },
            ["RefrenceType"] = new()
            {
                E(69, null, 69, "RefrenceType", "نوع ارجاع به جدول ها", 50),
                E(1671, 69, 1, "Catalogs", "جدول کاتالوگ ها", 1),
                E(1672, 69, 2, "Assets", "جدول دارایی ها", 2),
                E(1673, 69, 3, "OperationReports", "جدول گزارش های بهره برداری", 3),
                E(1674, 69, 4, "MaintenanceActivities", "جدول فعالیت های نگهداری", 4),
                E(1675, 69, 5, "HSE", "HSE", 5),
            },
            ["AttachmentType"] = new()
            {
                E(70, null, 70, "AttachmentType", "نوع فایل پیوست", 50),
                E(1680, 70, 1, "Image", "تصویر", 1),
                E(1681, 70, 2, "Video", "ویدئو", 2),
                E(1682, 70, 3, "Voice", "صوت", 3),
                E(1683, 70, 4, "Signature", "امضاء", 4),
                E(1684, 70, 1, "Document", "مستندات", 1),
            },
            ["ActivityReportAttributeType"] = new()
            {
                E(71, null, 1, "ActivityReportAttributeType", "نوع نیازمندی گزارش", 700),
                E(1691, 71, 1, "Asset", "دارایی", 1),
                E(1692, 71, 2, "Activity", "فعالیت", 2),
                E(1693, 71, 3, "Value", "مقدار", 3),
            },
            ["ReportFieldType"] = new()
            {
                E(72, null, 1, "ReportFieldType", "نوع فیلد گزارش", 701),
                E(1701, 72, 1, "Number", "عددی", 1),
                E(1702, 72, 2, "Text", "متن کوتاه", 2),
                E(1703, 72, 3, "TextArea", "متن بلند", 3),
                E(1704, 72, 4, "Boolean", "بله/خیر", 4),
                E(1705, 72, 5, "Date", "تاریخ", 5),
                E(1706, 72, 6, "Time", "ساعت", 6),
                E(1707, 72, 7, "Select", "انتخابی", 7),
                E(1708, 72, 8, "MultiSelect", "چندانتخابی", 8),
            },
            ["ReportFieldScope"] = new()
            {
                E(73, null, 1, "ReportFieldScope", "دامنه فیلد", 702),
                E(1711, 73, 0, "ReportLevel", "سطح گزارش", 1),
                E(1712, 73, 0, "ComplementInfo", "اطلاعات تکمیلی", 2),
                E(1713, 73, 1, "Unn1", "واحد 1", 3),
                E(1714, 73, 2, "Unn2", "واحد 2", 4),
                E(1715, 73, 3, "Unn3", "واحد 3", 5),
                E(1716, 73, 4, "Unn4", "واحد 4", 6),
                E(1717, 73, 7, "DataCenter", "اتاق سرور مدیریت", 7),
            },
            ["AssetStatusChangeSource"] = new()
            {
                E(74, null, 1, "AssetStatusChangeSource", "منبع تغییر وضعیت دارایی", 703),
                E(1721, 74, 1, "ActivityReport", "گزارش بهره‌برداری", 1),
                E(1722, 74, 2, "WorkOrder", "دستور کار", 2),
                E(1723, 74, 3, "Borrow", "امانت", 3),
                E(1724, 74, 4, "Return", "بازگشت از امانت", 4),
                E(1725, 74, 5, "Transfer", "انتقال", 5),
                E(1726, 74, 6, "Disposal", "اسقاط", 6),
                E(1727, 74, 7, "ManualEntry", "ثبت دستی", 7),
                E(1728, 74, 8, "MaintenanceActivity", "فعالیت نگهداری", 8),
            },
            ["MaintenanceResultSourceType"] = new()
            {
                E(75, null, 1, "MaintenanceResultSourceType", "نوع منبع نتیجه فعالیت", 704),
                E(1731, 75, 1, "ReportActivity", "از گزارش بهره‌برداری (فعالیت)", 1),
                E(1732, 75, 2, "ReportInspection", "از گزارش بهره‌برداری (بازدید)", 2),
                E(1733, 75, 3, "WorkOrderTask", "از تسک دستور کار", 3),
                E(1734, 75, 4, "DirectEntry", "ثبت مستقیم", 4),
            },
            ["MaintenanceResultStatus"] = new()
            {
                E(76, null, 1, "MaintenanceResultStatus", "وضعیت نتیجه فعالیت", 705),
                E(1741, 76, 1, "Success", "موفق", 1, null, "#28a745"),
                E(1742, 76, 2, "Failed", "ناموفق", 2, null, "#dc3545"),
                E(1743, 76, 3, "PartiallyCompleted", "نیمه‌کاره", 3, null, "#fd7e14"),
                E(1744, 76, 4, "Pending", "در انتظار بررسی", 4, null, "#ffc107"),
                E(1745, 76, 5, "Cancelled", "لغو شده", 5, null, "#6c757d"),
                E(1746, 76, 6, "Deferred", "به تعویق افتاده", 6, null, "#8b5cf6"),
            },
            // ⭐ خانواده‌های جدید
            ["LifecycleState"] = new()
            {
                E(1800, null, 1, "LifecycleState", "وضعیت چرخه عمر", 710, "برنامه‌ریزی، نصب، بلااستفاده، بازنشسته، اسقاط"),
                E(1801, 1800, 1, "Planned", "برنامه‌ریزی‌شده", 1),
                E(1802, 1800, 2, "Installed", "نصب‌شده", 2),
                E(1803, 1800, 3, "Idle", "بلااستفاده", 3),
                E(1804, 1800, 4, "Retired", "بازنشسته", 4),
                E(1805, 1800, 5, "Disposed", "اسقاط‌شده", 5),
            },
            ["AssetOrigin"] = new()
            {
                E(1810, null, 1, "AssetOrigin", "منشأ دارایی", 711),
                E(1811, 1810, 0, "Unknown", "نامشخص", 0),
                E(1812, 1810, 1, "Purchased", "خریداری شده", 1),
                E(1813, 1810, 2, "Salvaged", "بازیابی شده", 2),
                E(1814, 1810, 3, "Transferred", "منتقل شده", 3),
                E(1815, 1810, 4, "Donated", "اهدا شده", 4),
            },
            ["VisibilityLevel"] = new()
            {
                E(1820, null, 1, "VisibilityLevel", "سطح دید", 712, "سطح دسترسی و اشتراک‌گذاری ردیف"),
                E(1821, 1820, 1, "Organization", "سازمانی", 1, "برای همهٔ واحدها قابل مشاهده"),
                E(1822, 1820, 2, "Unit", "اختصاصی واحد", 2, "فقط اعضای واحد مالک می‌بینند"),
                E(1823, 1820, 3, "Restricted", "محدود", 3, "فقط دارندگان Grant صریح می‌بینند"),
            },
            ["AccessScopeType"] = new()
            {
                E(1830, null, 1, "AccessScopeType", "نوع دامنهٔ دسترسی", 713, "دامنهٔ اثر دسترسی کاربر"),
                E(1831, 1830, 0, "Global", "سراسری", 1),
                E(1832, 1830, 1, "OrgUnit", "واحد سازمانی", 2),
                E(1833, 1830, 2, "EntryType", "نوع ورودی کاتالوگ", 3),
                E(1834, 1830, 3, "AssetCategory", "دستهٔ کاتالوگ", 4),
                E(1835, 1830, 4, "Asset", "دارایی", 5),
                E(1836, 1830, 5, "Warehouse", "انبار", 6),
                E(1837, 1830, 6, "ReportType", "نوع گزارش", 7),
                E(1838, 1830, 7, "Catalog", "آیتم کاتالوگ", 8),
            },
            ["AssetComponentType"] = new()
            {
                E(1840, null, 1, "AssetComponentType", "نوع قطعه", 714),
                E(1841, 1840, 1, "CatalogItem", "کاتالوگ", 1),
                E(1842, 1840, 2, "SubAsset", "دارایی", 2),
            },
        };

        private static SystemEnumEntity E(
            int id, int? parentId, int code, string name, string? title, int displayOrder,
            string? description = null, string? color = null)
            => new()
            {
                Id = id,
                ParentId = parentId,
                Code = code,
                Name = name,
                Title = title,
                Description = description,
                DisplayOrder = displayOrder,
                IsActive = true,
                IsSystem = true,
                Color = color,
                CreateDate = SeedDate,
                CreatedBy = 0,
            };
    }
}