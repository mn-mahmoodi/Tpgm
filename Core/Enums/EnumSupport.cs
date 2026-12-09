// ═══════════════════════════════════════════════════════════════════════════
//  Core/Enums/EnumSupport.cs — زیرساخت enumهای «ذخیره‌شده به‌صورت smallint»
//
//  قرارداد:
//   • هر enum از نوع پایهٔ short است؛ مقدار هر عضو = Code رکورد متناظر در SystemEnums (ریشه = نام خانواده).
//   • [SystemEnumFamily] نام ریشه را در SystemEnums مشخص می‌کند (مبنای Seed، بررسی هماهنگی و API برچسب‌ها).
//   • [EnumMeta] عنوان فارسی/توضیح/رنگ/آیکون هر عضو است (منبع حقیقت برای برچسب‌ها).
//   • نام اعضا «قرارداد دائمی» است: تغییر نام عضو = مهاجرت داده.
//
//  ⚠️ کامپایل‌نشده.
// ═══════════════════════════════════════════════════════════════════════════

using System.Collections.Concurrent;
using System.Reflection;
using System.Text;

namespace Core.Enums
{
    /// <summary>نام ریشهٔ SystemEnums برای این enum (پیش‌فرض: نام خود enum)</summary>
    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false)]
    public sealed class SystemEnumFamilyAttribute : Attribute
    {
        public SystemEnumFamilyAttribute(string name) => Name = name;
        public string Name { get; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }

    /// <summary>برچسب نمایشی یک عضو enum (برای UI، گزارش و Seed)</summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class EnumMetaAttribute : Attribute
    {
        public EnumMetaAttribute(string title) => Title = title;
        public string Title { get; }
        public string? Description { get; set; }
        public string? Color { get; set; }
        public string? Icon { get; set; }
    }

    public sealed record EnumItem(int Code, string Name, string Title, string? Description, string? Color, string? Icon);

    public sealed class EnumDescriptor
    {
        public EnumDescriptor(Type type, string family, string? title, string? description, bool isFlags, IReadOnlyList<EnumItem> items)
        { Type = type; Family = family; Title = title; Description = description; IsFlags = isFlags; Items = items; }

        public Type Type { get; }
        /// <summary>نام ریشه در SystemEnums</summary>
        public string Family { get; }
        public string? Title { get; }
        public string? Description { get; }
        public bool IsFlags { get; }
        public IReadOnlyList<EnumItem> Items { get; }

        public EnumItem? Find(int code) => Items.FirstOrDefault(i => i.Code == code);
    }

    /// <summary>فهرست و متادیتای enumها (با cache؛ مبتنی بر reflection روی اسمبلی Core)</summary>
    public static class EnumCatalog
    {
        private static readonly ConcurrentDictionary<Type, EnumDescriptor> Cache = new();
        private static readonly Lazy<IReadOnlyList<Type>> FamilyTypes = new(() =>
            typeof(SystemEnumFamilyAttribute).Assembly.GetTypes()
                .Where(t => t.IsEnum && (t.GetCustomAttribute<SystemEnumFamilyAttribute>() != null || t.GetFields().Any(f => f.GetCustomAttribute<EnumMetaAttribute>() != null)))
                .OrderBy(t => t.Name).ToList());

        public static EnumDescriptor Get(Type enumType)
        {
            enumType = Nullable.GetUnderlyingType(enumType) ?? enumType;
            return Cache.GetOrAdd(enumType, Build);
        }

        public static EnumDescriptor Get<TEnum>() where TEnum : struct, Enum => Get(typeof(TEnum));

        /// <summary>همهٔ enumهای دارای [SystemEnumFamily] (مبنای Seed، API و بررسی هماهنگی)</summary>
        public static IReadOnlyList<EnumDescriptor> Families() => FamilyTypes.Value.Select(Get).ToList();

        public static EnumDescriptor? FindByFamily(string family) =>
            Families().FirstOrDefault(f => string.Equals(f.Family, family, StringComparison.OrdinalIgnoreCase));

        private static EnumDescriptor Build(Type t)
        {
            var fam = t.GetCustomAttribute<SystemEnumFamilyAttribute>();
            var items = new List<EnumItem>();
            foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var meta = f.GetCustomAttribute<EnumMetaAttribute>();
                var code = Convert.ToInt32(f.GetRawConstantValue());
                items.Add(new EnumItem(code, f.Name, meta?.Title ?? f.Name, meta?.Description, meta?.Color, meta?.Icon));
            }
            return new EnumDescriptor(t, fam?.Name ?? t.Name, fam?.Title, fam?.Description,
                t.IsDefined(typeof(FlagsAttribute), false), items.OrderBy(i => i.Code).ToList());
        }
    }

    public static class EnumExtensions
    {
        /// <summary>مقدار عددی ذخیره‌شده (= Code در SystemEnums)</summary>
        public static int GetCode(this Enum value) => Convert.ToInt32(value);

        /// <summary>نام انگلیسی عضو (برای flags: فهرست با کاما)</summary>
        public static string GetName(this Enum value) => value.ToString();

        /// <summary>عنوان فارسی بر اساس [EnumMeta] (برای flags: عنوان‌ها با «،» جدا می‌شوند)</summary>
        public static string GetTitle(this Enum value)
        {
            var d = EnumCatalog.Get(value.GetType());
            var code = value.GetCode();
            if (!d.IsFlags) return d.Find(code)?.Title ?? value.ToString();
            var parts = d.Items.Where(i => i.Code != 0 && (code & i.Code) == i.Code).Select(i => i.Title).ToList();
            return parts.Count == 0 ? value.ToString() : string.Join("، ", parts);
        }

        /// <summary>آیا حداقل یکی از بیت‌های mask در مقدار روشن است؟ (برای فیلتر Flags)</summary>
        public static bool HasAny<TEnum>(this TEnum value, TEnum mask) where TEnum : struct, Enum =>
            (Convert.ToInt32(value) & Convert.ToInt32(mask)) != 0;

        public static int ToMask<TEnum>(params TEnum[] values) where TEnum : struct, Enum =>
            values.Aggregate(0, (acc, v) => acc | Convert.ToInt32(v));
    }

    /// <summary>تولید عبارت‌های SQL (CHECK، CASE، ستون محاسباتی) از روی enum</summary>
    public static class EnumSql
    {
        /// <summary>
        /// غیر Flags: [col] IN (120,121,...)   ·   Flags: ([col] &amp; mask) = [col] AND [col] &lt;&gt; 0.
        /// برای ستون nullable: [col] IS NULL OR (...)
        /// </summary>
        public static string CheckSql(string column, Type enumType, bool nullable)
        {
            var d = EnumCatalog.Get(enumType);
            string core;
            if (d.IsFlags)
            {
                var mask = d.Items.Aggregate(0, (a, i) => a | i.Code);
                core = $"([{column}] & {mask}) = [{column}] AND [{column}] <> 0";
            }
            else
            {
                core = $"[{column}] IN ({string.Join(", ", d.Items.Select(i => i.Code).Distinct())})";
            }
            return nullable ? $"[{column}] IS NULL OR ({core})" : core;
        }

        /// <summary>CASE [col] WHEN 120 THEN N'Available' ... END  (برای ستون محاسباتی غیرذخیره‌شده)</summary>
        public static string CaseSql(string column, Type enumType)
        {
            var d = EnumCatalog.Get(enumType);
            var sb = new StringBuilder($"CASE [{column}]");
            foreach (var i in d.Items) sb.Append($" WHEN {i.Code} THEN N'{i.Name.Replace("'", "''")}'");
            return sb.Append(" END").ToString();
        }

        /// <summary>برای Flags: نام اعضای روشن با کاما (مثلاً "Materials,GenerationAssets")</summary>
        public static string FlagsNamesSql(string column, Type enumType)
        {
            var d = EnumCatalog.Get(enumType);
            var sb = new StringBuilder();
            foreach (var i in d.Items.Where(x => x.Code != 0))
            {
                if (sb.Length > 0) sb.Append(" + ");
                sb.Append($"CASE WHEN ([{column}] & {i.Code}) = {i.Code} THEN N',{i.Name}' ELSE N'' END");
            }
            return $"STUFF({sb}, 1, 1, N'')";
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  برچسب‌ها (فارسی/رنگ/آیکون): کد + بازنویسی‌های ثبت‌شده در SystemEnums (مثلاً عنوانی که مدیر عوض کرده)
    // ───────────────────────────────────────────────────────────────────────
    public interface IEnumLabelProvider
    {
        string? GetTitle(Enum value);
        EnumItem? GetItem(Type enumType, int code);
        IReadOnlyList<EnumFamilyDto> GetAll();
        EnumFamilyDto? GetFamily(string family);
        /// <summary>بارگذاری مجدد بازنویسی‌ها از DB (پس از ویرایش SystemEnums)</summary>
        Task ReloadAsync(CancellationToken ct = default);
    }

    public sealed record EnumItemDto(int Code, string Name, string Title, string? Description, string? Color, string? Icon);
    public sealed record EnumFamilyDto(string Family, string Enum, string? Title, bool IsFlags, IReadOnlyList<EnumItemDto> Items);
}