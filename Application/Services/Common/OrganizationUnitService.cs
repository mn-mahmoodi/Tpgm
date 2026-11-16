using Application.DTOs.Common;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Common
{
    public class OrganizationUnitService : BaseService<OrganizationUnitEntity, OrganizationUnitDto, OrganizationUnitDto, int>, IOrganizationUnitService
    {
        public OrganizationUnitService(
            IRepository<OrganizationUnitEntity, int> repository,
            IMapper mapper,
            ILogger<OrganizationUnitService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<List<OrganizationUnitDto>> GetTreeAsync()
        {
            var allUnits = await _repository.Query()
                .Include(u => u.Manager).ThenInclude(m => m.People)
                .Include(u => u.CostCenter)
                .OrderBy(u => u.Depth).ThenBy(u => u.Path)
                .ToListAsync();

            var dtos = _mapper.Map<List<OrganizationUnitDto>>(allUnits);
            var lookup = dtos.ToLookup(d => d.ParentId);

            foreach (var dto in dtos)
            {
                dto.Children = lookup[dto.Id].OrderBy(c => c.Code).ToList();
            }

            // فقط ریشه‌ها را برمی‌گردانیم چون فرزندان به صورت تودرتو در آن‌ها قرار دارند
            return dtos.Where(d => d.ParentId == null).OrderBy(d => d.Code).ToList();
        }

        public async Task<List<OrganizationUnitDto>> GetChildrenAsync(int parentId)
        {
            var children = await _repository.Query()
                .Where(u => u.ParentId == parentId)
                .OrderBy(u => u.Code)
                .ToListAsync();

            return _mapper.Map<List<OrganizationUnitDto>>(children);
        }

        public override async Task<OrganizationUnitDto> CreateAsync(OrganizationUnitDto dto)
        {
            // منطق محاسبه Path و Depth
            if (dto.ParentId.HasValue)
            {
                var parent = await _repository.GetByIdAsync(dto.ParentId.Value);
                if (parent != null)
                {
                    dto.Depth = parent.Depth + 1;
                    dto.Path = $"{parent.Path.TrimEnd('/')}/{parent.Id}/";
                }
            }
            else
            {
                dto.Depth = 0;
                dto.Path = "/";
            }

            var created = await base.CreateAsync(dto);

            // به‌روزرسانی مسیر پس از دریافت ID
            var entity = await _repository.GetByIdAsync(created.Id);
            if (entity != null && entity.ParentId != null)
            {
                var parent = await _repository.GetByIdAsync(entity.ParentId.Value);
                if (parent != null)
                {
                    entity.Path = $"{parent.Path.TrimEnd('/')}/{entity.Id}/";
                    _repository.Update(entity);
                    await _repository.SaveChangesAsync();
                }
            }
            else if (entity != null && entity.ParentId == null)
            {
                entity.Path = $"/{entity.Id}/";
                _repository.Update(entity);
                await _repository.SaveChangesAsync();
            }

            return _mapper.Map<OrganizationUnitDto>(await _repository.GetByIdAsync(created.Id));
        }
    }
}