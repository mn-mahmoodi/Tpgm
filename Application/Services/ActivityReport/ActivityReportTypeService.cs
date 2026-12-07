using AutoMapper;
using Application.DTOs.ActivityReport;
using Core.Entities.ActivityReport;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.ActivityReport
{
    public interface IActivityReportTypeService
    {
        Task<List<ActivityReportTypeDto>> GetAllAsync(bool onlyActive, List<string> userPermissions, bool isAdmin = false);
        Task<ActivityReportTypeDto?> GetByIdAsync(int id);
        Task<ActivityReportTypeDto> CreateAsync(ActivityReportTypeCreateDto dto);
        Task<ActivityReportTypeDto> UpdateAsync(int id, ActivityReportTypeCreateDto dto);
        Task DeleteAsync(int id);
    }

    public class ActivityReportTypeService : IActivityReportTypeService
    {
        private readonly IRepository<ActivityReportTypeEntity, int> _repo;
        private readonly IMapper _mapper;

        public ActivityReportTypeService(
            IRepository<ActivityReportTypeEntity, int> repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<ActivityReportTypeDto>> GetAllAsync(bool onlyActive, List<string> userPermissions, bool isAdmin = false)
        {
            var query = _repo.Query()
                .Include(r => r.Department)
                .Include(r => r.Permission)
                .AsQueryable();

            if (onlyActive)
                query = query.Where(r => r.IsActive);

            var list = await query.OrderBy(r => r.DisplayOrder).ToListAsync();

            // ادمین همه انواع فعال را می‌بیند (admin در این سیستم Claim مجوزی ندارد)
            if (isAdmin)
                return _mapper.Map<List<ActivityReportTypeDto>>(list);

            // فیلتر بر اساس مجوز کاربر
            // توجه: مقادیر JWT از نوع Code هستند، بنابراین با Permission.Code مقایسه می‌شود
            if (userPermissions != null && userPermissions.Any())
            {
                list = list.Where(t =>
                    t.PermissionId == null ||
                    (t.Permission != null && userPermissions.Contains(t.Permission.Code.ToString()))
                ).ToList();
            }
            else
            {
                // کاربر بدون هیچ مجوزی — فقط انواع بدون PermissionId
                list = list.Where(t => t.PermissionId == null).ToList();
            }

            return _mapper.Map<List<ActivityReportTypeDto>>(list);
        }

        public async Task<ActivityReportTypeDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.Query()
                .Include(r => r.Department)
                .Include(r => r.Permission)
                .FirstOrDefaultAsync(r => r.Id == id);
            return entity == null ? null : _mapper.Map<ActivityReportTypeDto>(entity);
        }

        public async Task<ActivityReportTypeDto> CreateAsync(ActivityReportTypeCreateDto dto)
        {
            var entity = _mapper.Map<ActivityReportTypeEntity>(dto);
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }

        public async Task<ActivityReportTypeDto> UpdateAsync(int id, ActivityReportTypeCreateDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);
            _repo.Update(entity);
            await _repo.SaveChangesAsync();

            return await GetByIdAsync(id) ?? throw new Exception("Failed to reload");
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException();

            entity.IsActive = false;
            _repo.Update(entity);
            await _repo.SaveChangesAsync();
        }
    }
}
