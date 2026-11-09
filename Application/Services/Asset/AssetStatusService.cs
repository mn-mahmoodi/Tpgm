using AutoMapper;
using Application.DTOs.Asset;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Core.Entities.Asset;

namespace Application.Services.Asset
{
    public interface IAssetStatusService
    {
        Task<List<AssetStatusDto>> GetHistoryAsync(int assetId);
        Task<AssetStatusDto?> GetByIdAsync(int id);
        Task<AssetStatusDto> CreateAsync(CreateAssetStatusDto dto);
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

        public async Task<List<AssetStatusDto>> GetHistoryAsync(int assetId)
        {
            var list = await _repo.Query()
                .Include(s => s.Asset)
                .Include(s => s.Status)
                .Include(s => s.PreviousStatus)
                .Include(s => s.ChangeSourceType)
                .Include(s => s.ChangedBy)
                .Where(s => s.AssetId == assetId)
                .OrderByDescending(s => s.ChangedAt)
                .ToListAsync();
            return _mapper.Map<List<AssetStatusDto>>(list);
        }

        public async Task<AssetStatusDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.Query()
                .Include(s => s.Asset)
                .Include(s => s.Status)
                .Include(s => s.PreviousStatus)
                .Include(s => s.ChangeSourceType)
                .Include(s => s.ChangedBy)
                .FirstOrDefaultAsync(s => s.Id == id);
            return entity == null ? null : _mapper.Map<AssetStatusDto>(entity);
        }

        public async Task<AssetStatusDto> CreateAsync(CreateAssetStatusDto dto)
        {
            var asset = await _assetRepo.GetByIdAsync(dto.AssetId);
            if (asset == null) throw new NotFoundException("Asset not found");

            var previousStatusId = asset.StatusId;

            var entity = _mapper.Map<AssetStatusHistoryEntity>(dto);
            entity.PreviousStatusId = previousStatusId;
            entity.ChangedAt = DateTime.UtcNow;
            entity.ChangedById = _currentUser.UserId;

            await _repo.AddAsync(entity);

            // به‌روزرسانی وضعیت جاری دارایی
            asset.StatusId = dto.StatusId;
            _assetRepo.Update(asset);

            await _repo.SaveChangesAsync();
            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }
    }
}
