using Application.DTOs.Common;
using Application.Interfaces.System;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.System
{
    /// <summary>
    /// پیاده‌سازی سرویس خواندن SystemEnum
    /// ساخت درخت با Dictionary و پیمایش iterative/recursive برای O(n) — مناسب بیش از ۱۰۰۰ گره
    /// </summary>
    public class SystemEnumQueryService : ISystemEnumQueryService
    {
        private readonly IRepository<SystemEnumEntity, int> _repository;
        private readonly IMapper _mapper;

        public SystemEnumQueryService(
            IRepository<SystemEnumEntity, int> repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<SystemEnumTreeDto>> GetTreeAsync(int? parentId = null, bool includeInactive = false)
        {
            var query = _repository.Query().AsNoTracking();

            if (!includeInactive)
                query = query.Where(e => e.IsActive);

            var all = await query.ToListAsync();

            // ایندکس سریع برای همه گره‌ها
            var nodesById = all.ToDictionary(e => e.Id);
            var childrenByParent = all
                .Where(e => e.ParentId.HasValue)
                .GroupBy(e => e.ParentId!.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            // ریشه‌ها: یا والد مشخص شده، یا گره‌های بدون والد
            List<SystemEnumEntity> roots;
            if (parentId.HasValue)
            {
                roots = childrenByParent.TryGetValue(parentId.Value, out var children)
                    ? children
                    : new List<SystemEnumEntity>();
            }
            else
            {
                roots = all.Where(e => e.ParentId == null).ToList();
            }

            // اگر والدِ درخواستی به خاطر فیلتر غیرفعال‌ها حذف شده، والدهای یتیم به ریشه ارتقا می‌یابند
            if (!parentId.HasValue)
            {
                var orphanRoots = all
                    .Where(e => e.ParentId.HasValue && !nodesById.ContainsKey(e.ParentId.Value))
                    .ToList();
                roots.AddRange(orphanRoots);
            }

            var result = new List<SystemEnumTreeDto>(roots.Count);
            foreach (var root in roots.OrderBy(e => e.DisplayOrder).ThenBy(e => e.Title))
            {
                result.Add(BuildNode(root, childrenByParent));
            }

            return result;
        }

        public async Task<SystemEnumDetailDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            return entity == null ? null : _mapper.Map<SystemEnumDetailDto>(entity);
        }

        public async Task<List<SystemEnumDetailDto>> GetFlatAsync(int? parentId = null, bool includeInactive = false)
        {
            var query = _repository.Query().AsNoTracking();

            if (!includeInactive)
                query = query.Where(e => e.IsActive);

            if (parentId.HasValue)
                query = query.Where(e => e.ParentId == parentId.Value);

            var list = await query
                .OrderBy(e => e.DisplayOrder)
                .ThenBy(e => e.Title)
                .ToListAsync();

            return _mapper.Map<List<SystemEnumDetailDto>>(list);
        }

        private SystemEnumTreeDto BuildNode(
            SystemEnumEntity entity,
            Dictionary<int, List<SystemEnumEntity>> childrenByParent)
        {
            var dto = _mapper.Map<SystemEnumTreeDto>(entity);

            if (childrenByParent.TryGetValue(entity.Id, out var children))
            {
                foreach (var child in children.OrderBy(e => e.DisplayOrder).ThenBy(e => e.Title))
                {
                    dto.Children.Add(BuildNode(child, childrenByParent));
                }
            }

            return dto;
        }
    }
}