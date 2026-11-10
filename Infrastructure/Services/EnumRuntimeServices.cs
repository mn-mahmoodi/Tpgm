// ═══════════════════════════════════════════════════════════════════════════
//  EnumRuntimeServices.cs — سرویس‌های زمان اجرای enumها
//    ۱) EnumLabelProvider (Infrastructure)  : برچسب فارسی/رنگ/آیکون؛ پایه = [EnumMeta]، بازنویسی از SystemEnums (cache)
//    ۲) EnumConsistencyChecker (Infrastructure): مقایسهٔ enum در کد با ریشه‌ها/مقدارهای SystemEnums (فقط گزارش)
//    ۳) EnumTitleResolver (Application)       : AutoMapper — نگاشت مقدار enum به عنوان فارسی در DTO
//    ۴) EnumsController (Api)                 : GET api/enums  ,  GET api/enums/{family}   ← منبع Dropdownهای فرانت
//
//  ثبت در DI (Program.cs / AddInfrastructureServices):
//      services.AddSingleton<IEnumLabelProvider, EnumLabelProvider>();
//      // پس از Seed:  await app.Services.GetRequiredService<IEnumLabelProvider>().ReloadAsync();
//  ⚠️ کامپایل‌نشده.
// ═══════════════════════════════════════════════════════════════════════════



using Core.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public sealed class EnumLabelProvider : IEnumLabelProvider
    {
        private readonly IServiceScopeFactory _scopes;
        // (Family, Code) → بازنویسی ثبت‌شده در DB
        private volatile Dictionary<(string, int), EnumItem> _overrides = new();

        public EnumLabelProvider(IServiceScopeFactory scopes) => _scopes = scopes;

        public async Task ReloadAsync(CancellationToken ct = default)
        {
            using var scope = _scopes.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var rows = await (from c in ctx.SystemEnums.AsNoTracking()
                              join p in ctx.SystemEnums.AsNoTracking() on c.ParentId equals p.Id
                              where p.ParentId == null
                              select new { Family = p.Name, c.Code, c.Name, c.Title, c.Description, c.Color, c.Icon }).ToListAsync(ct);

            var map = new Dictionary<(string, int), EnumItem>();
            foreach (var r in rows)
                if (!string.IsNullOrWhiteSpace(r.Title))
                    map[(r.Family, r.Code)] = new EnumItem(r.Code, r.Name, r.Title!, r.Description, r.Color, r.Icon);
            _overrides = map;
        }

        public EnumItem? GetItem(Type enumType, int code)
        {
            var d = EnumCatalog.Get(enumType);
            var baseItem = d.Find(code);
            if (baseItem == null) return null;
            if (_overrides.TryGetValue((d.Family, code), out var o))
                return baseItem with
                {
                    Title = o.Title,
                    Description = o.Description ?? baseItem.Description,
                    Color = o.Color ?? baseItem.Color,
                    Icon = o.Icon ?? baseItem.Icon
                };
            return baseItem;
        }

        public string? GetTitle(Enum value)
        {
            var d = EnumCatalog.Get(value.GetType());
            var code = value.GetCode();
            if (!d.IsFlags) return GetItem(value.GetType(), code)?.Title ?? value.ToString();
            var parts = d.Items.Where(i => i.Code != 0 && (code & i.Code) == i.Code)
                .Select(i => GetItem(value.GetType(), i.Code)?.Title ?? i.Title);
            return string.Join("، ", parts);
        }

        public IReadOnlyList<EnumFamilyDto> GetAll() => EnumCatalog.Families().Select(ToDto).ToList();

        public EnumFamilyDto? GetFamily(string family)
        {
            var d = EnumCatalog.FindByFamily(family);
            return d == null ? null : ToDto(d);
        }

        private EnumFamilyDto ToDto(EnumDescriptor d) => new(
            d.Family, d.Type.Name, d.Title, d.IsFlags,
            d.Items.Select(i => GetItem(d.Type, i.Code) ?? i)
                   .Select(i => new EnumItemDto(i.Code, i.Name, i.Title, i.Description, i.Color, i.Icon)).ToList());
    }

    /// <summary>
    /// مقایسهٔ enumهای کد با SystemEnums: ریشهٔ ناموجود، مقدار ناموجود، Code/Name ناهمخوان، مقدار اضافه در DB.
    /// فقط لاگ می‌کند (تعداد مورد را برمی‌گرداند). در شروع برنامه و در CI صدا بزنید.
    /// </summary>
    public static class EnumConsistencyChecker
    {
        public static async Task<int> CheckAsync(AppDbContext ctx, ILogger log, CancellationToken ct = default)
        {
            var problems = 0;
            var roots = await ctx.SystemEnums.AsNoTracking().Where(e => e.ParentId == null).ToListAsync(ct);
            var kids = await ctx.SystemEnums.AsNoTracking().Where(e => e.ParentId != null).ToListAsync(ct);

            foreach (var d in EnumCatalog.Families())
            {
                var root = roots.FirstOrDefault(r => r.Name == d.Family);
                if (root == null) { log.LogWarning("Enum {Enum}: ریشهٔ «{Family}» در SystemEnums نیست.", d.Type.Name, d.Family); problems++; continue; }

                var dbItems = kids.Where(k => k.ParentId == root.Id).ToList();
                foreach (var i in d.Items)
                {
                    var byName = dbItems.FirstOrDefault(k => k.Name == i.Name);
                    if (byName == null) { log.LogWarning("Enum {Enum}.{Member}: در SystemEnums نیست.", d.Type.Name, i.Name); problems++; }
                    else if (byName.Code != i.Code) { log.LogWarning("Enum {Enum}.{Member}: Code در کد={Code} ولی در DB={DbCode}.", d.Type.Name, i.Name, i.Code, byName.Code); problems++; }
                }
                foreach (var k in dbItems.Where(k => d.Items.All(i => i.Name != k.Name)))
                { log.LogWarning("SystemEnums «{Family}/{Name}» (Code={Code}) در enum کد تعریف نشده.", d.Family, k.Name, k.Code); problems++; }
            }
            if (problems == 0) log.LogInformation("هماهنگی enumها با SystemEnums: بدون مشکل.");
            return problems;
        }
    }
}



