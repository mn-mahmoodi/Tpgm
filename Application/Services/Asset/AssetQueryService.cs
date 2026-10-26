using Application.DTOs.Asset;
using Application.Interfaces.Asset;
using Application.Services;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.Extensions.Logging;

namespace Application.Services.Asset
{
    public class AssetQueryService : BaseReadService<AssetEntity, AssetListDto, AssetDto, int>, IAssetQueryService
    {
        public AssetQueryService(
            IRepository<AssetEntity, int> repo,
            IMapper mapper,
            ILogger<AssetQueryService> logger)
            : base(repo, mapper, logger)
        {
        }

        // اگر متدهای اختصاصی مثل جستجو بر اساس کاتالوگ دارید، اینجا پیاده‌سازی کنید.
    }
}