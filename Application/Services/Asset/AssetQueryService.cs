using Application.DTOs.Asset;
using Application.Interfaces.Asset;
using Application.Services;
using AutoMapper;
using Core.Entities;
using Core.Entities.Asset;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Asset
{
    public class AssetQueryService : BaseReadService<AssetEntity, AssetListDto, AssetDto, int>, IAssetQueryService
    {
        private readonly IRepository<AssetLocationHistoryEntity, int> _historyRepo;
        private readonly IRepository<LocationEntity, int> _locationRepo;
        private readonly IRepository<AttachmentEntity, int> _attachmentRepo;
        private readonly IRepository<OrganizationUnitEntity, int> _orgUnitRepo;

        public AssetQueryService(
            IRepository<AssetEntity, int> repo,
            IRepository<AssetLocationHistoryEntity, int> historyRepo,
            IRepository<LocationEntity, int> locationRepo,
            IRepository<AttachmentEntity, int> attachmentRepo,
            IRepository<OrganizationUnitEntity, int> orgUnitRepo,
            IMapper mapper,
            ILogger<AssetQueryService> logger)
            : base(repo, mapper, logger)
        {
            _historyRepo = historyRepo;
            _locationRepo = locationRepo;
            _attachmentRepo = attachmentRepo;
            _orgUnitRepo = orgUnitRepo;
        }

        public override async Task<AssetDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.Query()
                .AsNoTracking()
                .Include(a => a.Catalog)
                .Include(a => a.Location)
                .Include(a => a.CurrentHolder).ThenInclude(m => m!.People)
                .Include(a => a.MaintenanceActivities)
                    .ThenInclude(ma => ma.MaintenanceActivity)
                .Include(a => a.Components).ThenInclude(c => c.Catalog)
                .Include(a => a.Components).ThenInclude(c => c.ChildAsset)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (entity == null) return null;

            var dto = _mapper.Map<AssetDto>(entity);

            // ⭐ دریافت تصویر اصلی برای دارایی
            var assetAttachment = await _attachmentRepo.Query()
                .AsNoTracking()
                .Where(a => a.ReferenceType == ReferenceType.Assets
                         && a.ReferenceId == id
                         && a.IsPrimary
                         && !a.IsDeleted)
                .Select(a => a.ThumbnailUrl ?? a.FileUrl)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrEmpty(assetAttachment))
            {
//                 dto.PrimaryImageUrl = assetAttachment;
            }
            else
            {
                // ⭐ اگر تصویر اختصاصی ندارد، از تصویر کاتالوگ استفاده کن (همانند EnrichListAsync)
                var catalogAttachment = await _attachmentRepo.Query()
                    .AsNoTracking()
                    .Where(a => a.ReferenceType == ReferenceType.Catalogs
                             && a.ReferenceId == entity.CatalogId
                             && a.AttachmentType == AttachmentType.Image
                             && !a.IsDeleted)
                    .OrderByDescending(a => a.IsPrimary)
                    .ThenBy(a => a.Id)
                    .Select(a => a.ThumbnailUrl ?? a.FileUrl)
                    .FirstOrDefaultAsync();

                if (!string.IsNullOrEmpty(catalogAttachment))
                {
//                     dto.PrimaryImageUrl = catalogAttachment;
                }
            }

            return dto;
        }

        public async Task<PagedResult<AssetListDto>> SearchAsync(string? term, int page, int pageSize, bool onlyActive = true)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

            try
            {
                var query = _repository.Query().AsNoTracking();

                if (onlyActive)
                    query = query.Where(a => !a.IsDeleted);

                if (!string.IsNullOrWhiteSpace(term))
                {
                    var t = term.Trim();
                    query = query.Where(a =>
                        a.AssetNumber.Contains(t) ||
                        (a.Title != null && a.Title.Contains(t)) ||
                        (a.SerialNumber != null && a.SerialNumber.Contains(t)) ||
                        (a.Barcode != null && a.Barcode.Contains(t)) ||
                        (a.LocationBasedCode != null && a.LocationBasedCode.Contains(t)) ||
                        (a.Catalog != null && a.Catalog.Title.Contains(t)));
                }

                // همان includeهای GetAllAsync، بر اساس AssetListDto
                query = ApplyIncludesFromDto(query, typeof(AssetListDto));

                var total = await query.CountAsync();

                var entities = await query
                    .OrderBy(a => a.AssetNumber)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var dtos = _mapper.Map<List<AssetListDto>>(entities);
                await EnrichListAsync(dtos, entities);
                return new PagedResult<AssetListDto>
                {
                    Items = dtos,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = total
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching assets with term '{Term}'", term);
                throw;
            }
        }

        // ⭐ متد جدید برای دریافت تاریخچه مکان
        public async Task<List<AssetLocationHistoryDto>> GetLocationHistoryAsync(int assetId)
        {
            var records = await _historyRepo.Query()
                .AsNoTracking()
                .Include(h => h.Location)
                .Include(h => h.Holder).ThenInclude(m => m!.People)
                .Where(h => h.AssetId == assetId)
                .OrderByDescending(h => h.FromDate)
                .ToListAsync();

            var result = new List<AssetLocationHistoryDto>();

            foreach (var rec in records)
            {
                var dto = new AssetLocationHistoryDto
                {
                    Id = rec.Id,
                    AssetId = rec.AssetId,
                    LocationId = rec.LocationId,
                    LocationName = rec.Location?.Name,
                    Code = rec.Code,
                    HolderId = rec.HolderId,
                    HolderName = rec.Holder?.People != null
                        ? $"{rec.Holder.People.Name} {rec.Holder.People.LastName}".Trim()
                        : null,
                    FromDate = rec.FromDate,
                    ToDate = rec.ToDate,
                    Remarks = rec.Remarks
                };

                // محاسبه FullPath با استفاده از ParentId
                if (rec.Location != null)
                {
//                     dto.LocationFullPath = await BuildLocationFullPathAsync(rec.Location);
                }

                result.Add(dto);
            }

            return result;
        }

        // ⭐ متد کمکی برای ساخت FullPath
        private async Task<string> BuildLocationFullPathAsync(LocationEntity location)
        {
            var path = new List<string>();
            var current = location;
            int depth = 0;

            while (current != null && depth < 10) // محدودیت برای جلوگیری از حلقه بی‌نهایت
            {
                path.Insert(0, current.Name);
                if (current.ParentId == null) break;

                current = await _locationRepo.Query()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == current.ParentId);
                depth++;
            }

            return string.Join(" > ", path);
        }

        protected override IQueryable<AssetEntity> ApplyFilter(IQueryable<AssetEntity> query, string filter)
            => ApplyAssetFilter(query, filter);

        protected override IQueryable<AssetEntity> ApplySearch(IQueryable<AssetEntity> query, string term)
            => ApplySearchTerm(query, term);

        protected override IQueryable<AssetEntity> ApplyDefaultOrdering(IQueryable<AssetEntity> query)
            => query.OrderBy(a => a.AssetNumber);


        // پشتیبانی از:  field eq value [and field eq value ...]
        private static IQueryable<AssetEntity> ApplyAssetFilter(IQueryable<AssetEntity> query, string? filter)
        {
            if (string.IsNullOrWhiteSpace(filter)) return query;

            var clauses = filter.Split(" and ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var clause in clauses)
            {
                var parts = clause.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 3 || !parts[1].Equals("eq", StringComparison.OrdinalIgnoreCase))
                    throw new BadRequestException($"Invalid filter clause '{clause}'");

                var field = parts[0].ToLowerInvariant();
                var value = parts[2].Trim().Trim('\'', '"');

                switch (field)
                {
                    // ⭐ enum: AssetStatus — هم "status" و هم "statusid" پذیرفته می‌شود (سازگاری با فرانت فعلی)
                    case "status":
                    case "statusid":
                        {
                            var status = ParseEnum<AssetStatus>(value, field);
                            query = query.Where(a => a.Status == status);
                            break;
                        }
                    case "ownerorgunitid":
                        query = query.Where(a => a.OwnerOrgUnitId == ParseInt(value, field));
                        break;

                    // ⭐ enum: Condition? (nullable) — هم "condition" و هم "conditionid"
                    case "condition":
                    case "conditionid":
                        {
                            var condition = ParseEnum<Condition>(value, field);
                            query = query.Where(a => a.Condition == condition);
                            break;
                        }

                    // این‌ها همچنان int هستند — بدون تغییر
                    case "locationid":
                        query = query.Where(a => a.LocationId == ParseInt(value, field));
                        break;

                    case "currentholderid":
                        query = query.Where(a => a.CurrentHolderId == ParseInt(value, field));
                        break;

                    case "catalogid":
                        query = query.Where(a => a.CatalogId == ParseInt(value, field));
                        break;

                    default:
                        throw new BadRequestException($"Filtering by '{parts[0]}' is not allowed");
                }
            }
            return query;
        }

        /// <summary>
        /// پارس رشته به int — برای فیلدهایی که هنوز نوع int دارند.
        /// </summary>
        private static int ParseInt(string value, string field) =>
            int.TryParse(value, out var n)
                ? n
                : throw new BadRequestException($"Invalid value for '{field}'");

        /// <summary>
        /// پارس رشته به enum — هم مقدار عددی (Code) و هم نام عضو را می‌پذیرد.
        /// مقدار نامعتبر → BadRequestException.
        /// </summary>
        private static TEnum ParseEnum<TEnum>(string value, string field) where TEnum : struct, Enum
        {
            // 1) عدد → اعتبارسنجی و cast
            if (int.TryParse(value, out var n))
            {
                if (!Enum.IsDefined(typeof(TEnum), n))
                    throw new BadRequestException($"Invalid value '{value}' for '{field}'");
                return (TEnum)Enum.ToObject(typeof(TEnum), n);
            }

            // 2) نام عضو (case-insensitive)
            if (Enum.TryParse<TEnum>(value, ignoreCase: true, out var parsed)
                && Enum.IsDefined(typeof(TEnum), parsed))
            {
                return parsed;
            }

            throw new BadRequestException($"Invalid value '{value}' for '{field}'");
        }

        protected override async Task EnrichListAsync(List<AssetListDto> items, List<AssetEntity> entities)
        {
            if (items.Count == 0) return;
            var assetIds = entities.Select(e => e.Id).ToList();
            var catalogIds = entities.Select(e => e.CatalogId).Distinct().ToList();

            // === بخش تصاویر (بدون تغییر) ===
            var own = await _attachmentRepo.Query().AsNoTracking()
                .Where(a => a.ReferenceType == Core.Enums.ReferenceType.Assets && assetIds.Contains(a.ReferenceId)
                         && a.IsPrimary && !a.IsDeleted)
                .Select(a => new { a.ReferenceId, Url = a.ThumbnailUrl ?? a.FileUrl })
                .ToListAsync();

            var inherited = await _attachmentRepo.Query().AsNoTracking()
                .Where(a => a.ReferenceType == ReferenceType.Catalogs && a.AttachmentType == AttachmentType.Image
                         && catalogIds.Contains(a.ReferenceId) && !a.IsDeleted)
                .OrderByDescending(a => a.IsPrimary).ThenBy(a => a.Id)
                .Select(a => new { a.ReferenceId, Url = a.ThumbnailUrl ?? a.FileUrl })
                .ToListAsync();

            var ownMap = own.GroupBy(x => x.ReferenceId).ToDictionary(g => g.Key, g => g.First().Url);
            var catMap = inherited.GroupBy(x => x.ReferenceId).ToDictionary(g => g.Key, g => g.First().Url);

            // === ⭐ بخش جدید: دریافت نام واحدهای سازمانی ===
            var orgUnitIds = entities.Select(e => e.OwnerOrgUnitId).Distinct().ToList();
            var orgUnits = await _orgUnitRepo.Query().AsNoTracking()
                .Where(o => orgUnitIds.Contains(o.Id))
                .Select(o => new { o.Id, o.Name })
                .ToListAsync();
            var orgUnitMap = orgUnits.ToDictionary(o => o.Id, o => o.Name);

            for (int i = 0; i < items.Count; i++)
            {
                var e = entities[i];

                // تنظیم تصویر
// //                 if (ownMap.TryGetValue(e.Id, out var u)) { items[i].PrimaryImageUrl = u; items[i].ImageSource = "asset"; }
// //                 else if (catMap.TryGetValue(e.CatalogId, out var c)) { items[i].PrimaryImageUrl = c; items[i].ImageSource = "catalog"; }
//                 else { items[i].ImageSource = "none"; }

                // ⭐ تنظیم نام واحد سازمانی
                if (orgUnitMap.TryGetValue(e.OwnerOrgUnitId, out var orgName))
                {
                    items[i].OwnerOrgUnitName = orgName;
                }
            }
        }

        // جستجوی متنی مشترک بین Search و Query
        private static IQueryable<AssetEntity> ApplySearchTerm(IQueryable<AssetEntity> query, string? term)
        {
            if (string.IsNullOrWhiteSpace(term)) return query;
            var t = term.Trim();
            return query.Where(a =>
                a.AssetNumber.Contains(t) ||
                a.Title.Contains(t) ||
                (a.SerialNumber != null && a.SerialNumber.Contains(t)) ||
                (a.Barcode != null && a.Barcode.Contains(t)) ||
                (a.LocationBasedCode != null && a.LocationBasedCode.Contains(t)) ||
                a.Catalog.Title.Contains(t));
        }

    }
}