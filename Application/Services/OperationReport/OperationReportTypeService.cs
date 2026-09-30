using AutoMapper;
using Application.DTOs.OperationReport;
using Core.Entities.OperationReport;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.OperationReport
{
    public interface IOperationReportTypeService
    {
        Task<List<OperationReportTypeDto>> GetAllAsync(bool onlyActive, List<string> userPermissions, bool isAdmin = false);
        Task<OperationReportTypeDto?> GetByIdAsync(int id);
        Task<OperationReportTypeDto> CreateAsync(CreateOperationReportTypeDto dto);
        Task<OperationReportTypeDto> UpdateAsync(int id, CreateOperationReportTypeDto dto);
        Task DeleteAsync(int id);
    }

    public class OperationReportTypeService : IOperationReportTypeService
    {
        private readonly IRepository<OperationReportTypeEntity, int> _repo;
        private readonly IMapper _mapper;

        public OperationReportTypeService(
            IRepository<OperationReportTypeEntity, int> repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<OperationReportTypeDto>> GetAllAsync(bool onlyActive, List<string> userPermissions, bool isAdmin = false)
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
                return _mapper.Map<List<OperationReportTypeDto>>(list);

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

            return _mapper.Map<List<OperationReportTypeDto>>(list);
        }

        public async Task<OperationReportTypeDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.Query()
                .Include(r => r.Department)
                .Include(r => r.Permission)
                .FirstOrDefaultAsync(r => r.Id == id);
            return entity == null ? null : _mapper.Map<OperationReportTypeDto>(entity);
        }

        public async Task<OperationReportTypeDto> CreateAsync(CreateOperationReportTypeDto dto)
        {
            var entity = _mapper.Map<OperationReportTypeEntity>(dto);
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }

        public async Task<OperationReportTypeDto> UpdateAsync(int id, CreateOperationReportTypeDto dto)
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
