using Application.DTOs.Common;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Exceptions;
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
                dto.Children = lookup[dto.Id].OrderBy(c => c.Code).ToList();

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

            var entity = await _repository.GetByIdAsync(created.Id);
            if (entity != null)
            {
                entity.Path = entity.ParentId == null
                    ? $"/{entity.Id}/"
                    : $"{entity.Path.TrimEnd('/')}/{entity.Id}/";
                _repository.Update(entity);
                await _repository.SaveChangesAsync();
            }

            return _mapper.Map<OrganizationUnitDto>(await _repository.GetByIdAsync(created.Id));
        }

        // ⭐ اضافه‌شده: بازمحاسبه Path/Depth زیردرخت هنگام جابه‌جایی
        public override async Task UpdateAsync(int id, OrganizationUnitDto dto)
        {
            var entity = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"OrganizationUnit {id} not found");

            var oldParentId = entity.ParentId;
            var oldPath = entity.Path;

            _mapper.Map(dto, entity);

            // اگر ParentId تغییر کرد، Path/Depth را بازمحاسبه کن
            if (oldParentId != entity.ParentId)
            {
                if (entity.ParentId.HasValue)
                {
                    var parent = await _repository.GetByIdAsync(entity.ParentId.Value)
                        ?? throw new BadRequestException("Parent OrganizationUnit not found");
                    entity.Depth = parent.Depth + 1;
                    entity.Path = $"{parent.Path.TrimEnd('/')}/{entity.Id}/";
                }
                else
                {
                    entity.Depth = 0;
                    entity.Path = $"/{entity.Id}/";
                }

                _repository.Update(entity);
                await _repository.SaveChangesAsync();

                // به‌روزرسانی زیردرخت
                await RecomputeSubtreeAsync(id, oldPath, entity.Path);
            }
            else
            {
                _repository.Update(entity);
                await _repository.SaveChangesAsync();
            }
        }

        private async Task RecomputeSubtreeAsync(int rootId, string oldPath, string newPath)
        {
            // همه‌ی فرزندان قدیمی (با پیشوند oldPath)
            var descendants = await _repository.Query()
                .Where(u => u.Path.StartsWith(oldPath) && u.Id != rootId)
                .ToListAsync();

            foreach (var d in descendants)
            {
                d.Path = d.Path.Replace(oldPath, newPath);
                _repository.Update(d);
            }

            await _repository.SaveChangesAsync();
        }
    }
}