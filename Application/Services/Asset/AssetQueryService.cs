using Application.DTOs.Asset;
using Application.Interfaces.Asset;
using Application.Services;
using AutoMapper;
using Core.Entities;
using Core.Entities.Asset;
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

        public AssetQueryService(
            IRepository<AssetEntity, int> repo,
            IRepository<AssetLocationHistoryEntity, int> historyRepo,
            IRepository<LocationEntity, int> locationRepo,
            IMapper mapper,
            ILogger<AssetQueryService> logger)
            : base(repo, mapper, logger)
        {
            _historyRepo = historyRepo;
            _locationRepo = locationRepo;
        }

        // ⭐ بازنویسی GetByIdAsync برای بارگذاری LocationBasedCode
        public override async Task<AssetDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.Query()
                .AsNoTracking()
                .Include(a => a.Catalog)
                .Include(a => a.Location)
                .Include(a => a.Status)
                .Include(a => a.Condition)
                .Include(a => a.CurrentHolder).ThenInclude(m => m!.People)
                .Include(a => a.Department)
                .Include(a => a.MaintenanceActivities)
                    .ThenInclude(ma => ma.MaintenanceActivity)
                .Include(a => a.Components).ThenInclude(c => c.CatalogItem)
                .Include(a => a.Components).ThenInclude(c => c.ChildAsset)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (entity == null) return null;

            return _mapper.Map<AssetDto>(entity);
        }

        // ⭐ متد جدید برای دریافت تاریخچه مکان
        public async Task<List<AssetLocationHistoryDto>> GetLocationHistoryAsync(int assetId)
        {
            var records = await _historyRepo.Query()
                .AsNoTracking()
                .Include(h => h.Location)
                .Include(h => h.Holder).ThenInclude(m => m!.People)
                .Include(h => h.ChangedBy)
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
                    Remarks = rec.Remarks,
                    ChangedById = rec.ChangedById,
                    ChangedByName = rec.ChangedBy?.UserName
                };

                // محاسبه FullPath با استفاده از ParentId
                if (rec.Location != null)
                {
                    dto.LocationFullPath = await BuildLocationFullPathAsync(rec.Location);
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
    }
}