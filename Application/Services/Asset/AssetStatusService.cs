using Application.DTOs.Asset;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Entities.Asset;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Asset
{
    public interface IAssetStatusService
    {
        Task<List<AssetStatusHistoryDto>> GetHistoryAsync(int assetId);
        Task<AssetStatusHistoryDto?> GetByIdAsync(int id);
        Task<AssetStatusHistoryDto> CreateAsync(CreateAssetStatusDto dto);
    }

    public class AssetStatusService : IAssetStatusService
    {
        private readonly IRepository<AssetStatusHistoryEntity, int> _repo;
        private readonly IRepository<AssetEntity, int> _assetRepo;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public AssetStatusService(
            IRepository<AssetStatusHistoryEntity, int> repo,
            IRepository<AssetEntity, int> assetRepo,
            ICurrentUserService currentUser,
            IMapper mapper)
        {
            _repo = repo;
            _assetRepo = assetRepo;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<List<AssetStatusHistoryDto>> GetHistoryAsync(int assetId)
        {
            var list = await _repo.Query()
                .Include(s => s.Asset)
                .Where(s => s.AssetId == assetId)
                .OrderByDescending(s => s.FromDate)
                .ToListAsync();
            return _mapper.Map<List<AssetStatusHistoryDto>>(list);
        }

        public async Task<AssetStatusHistoryDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.Query()
                .Include(s => s.Asset)
                .FirstOrDefaultAsync(s => s.Id == id);
            return entity == null ? null : _mapper.Map<AssetStatusHistoryDto>(entity);
        }

        public async Task<AssetStatusHistoryDto> CreateAsync(CreateAssetStatusDto dto)
        {
            var asset = await _assetRepo.GetByIdAsync(dto.AssetId)
                ?? throw new NotFoundException("Asset not found");
            if (asset.Status == dto.Status)
                throw new BadRequestException("Asset already has this status");

            var now = DateTime.UtcNow;
            foreach (var open in await _repo.Query()
                .Where(s => s.AssetId == asset.Id && s.ToDate == null).ToListAsync())
                open.ToDate = now;

            var entity = _mapper.Map<AssetStatusHistoryEntity>(dto);
            entity.PreviousStatus = asset.Status;
            entity.FromDate = now;
            entity.ChangeSourceType = MaintenanceSourceType.ManualEntry;
            await _repo.AddAsync(entity);
            asset.Status = dto.Status;
            await _repo.SaveChangesAsync();
            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }
    }
}
