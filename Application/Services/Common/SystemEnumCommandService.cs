using Application.DTOs.Common;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Common
{
    /// <summary>
    /// پیاده‌سازی سرویس نوشتن SystemEnum
    /// - ایجاد با شناسه دستی از طریق IDENTITY_INSERT (در مخزن، با try/finally)
    /// - ویرایش بدون تغییر Id
    /// - حذف مشروط به نداشتن فرزند و نبود ارجاع از سایر جداول
    /// </summary>
    public class SystemEnumCommandService : ISystemEnumCommandService
    {
        private readonly ISystemEnumRepository _repository;
        private readonly IMapper _mapper;

        public SystemEnumCommandService(
            ISystemEnumRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<SystemEnumDetailDto> CreateAsync(CreateSystemEnumDto dto)
        {
            Validate(dto.Name, dto.Title);

            if (dto.ParentId.HasValue)
            {
                var parentExists = await _repository.AnyAsync(e => e.Id == dto.ParentId.Value);
                if (!parentExists)
                    throw new BadRequestException("والد انتخاب‌شده یافت نشد");
            }

            var entity = _mapper.Map<SystemEnumEntity>(dto);

            if (dto.Id.HasValue)
            {
                entity.Id = dto.Id.Value;
                entity = await _repository.AddWithManualIdAsync(entity);
            }
            else
            {
                await _repository.AddAsync(entity);
                await _repository.SaveChangesAsync();
            }

            return _mapper.Map<SystemEnumDetailDto>(entity);
        }

        public async Task<SystemEnumDetailDto> UpdateAsync(int id, UpdateSystemEnumDto dto)
        {
            if (dto.Id != id)
                throw new BadRequestException("شناسه ارسالی با مسیر درخواست مطابقت ندارد");

            Validate(dto.Name, dto.Title);

            var entity = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"SystemEnum با شناسه {id} یافت نشد");

            // جلوگیری از قرار دادن والد روی خودِ گره یا زیرمجموعه‌هایش (شکستن درخت)
            if (dto.ParentId.HasValue)
            {
                if (dto.ParentId.Value == id)
                    throw new BadRequestException("والد گره نمی‌تواند خودِ همان گره باشد");

                if (dto.ParentId.HasValue)
                {
                    var isDescendant = await IsDescendantAsync(dto.ParentId.Value, id);
                    if (isDescendant)
                        throw new BadRequestException("والد انتخاب‌شده از زیرمجموعه‌های همین گره است");
                }
            }

            // به‌روزرسانی همه فیلدها به جز Id
            entity.ParentId = dto.ParentId;
            entity.Name = dto.Name;
            entity.Code = ParseCode(dto.Code);
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.DisplayOrder = dto.DisplayOrder;
            entity.IsActive = dto.IsActive;
            entity.IsSystem = dto.IsSystem;
            entity.Icon = dto.Icon;
            entity.Color = dto.Color;
            entity.BadgeColor = dto.BadgeColor;
            entity.Metadata = dto.Metadata;
            entity.LocalizationKey = dto.LocalizationKey;

            _repository.Update(entity);
            await _repository.SaveChangesAsync();

            return _mapper.Map<SystemEnumDetailDto>(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"SystemEnum با شناسه {id} یافت نشد");

            var childCount = await _repository.CountChildrenAsync(id);
            if (childCount > 0)
                throw new BadRequestException("این Enum دارای فرزند است و قابل حذف نیست");

            if (await _repository.IsReferencedAsync(id))
                throw new BadRequestException("این Enum در بخش‌های دیگر سیستم مورد استفاده قرار گرفته و قابل حذف نیست");

            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }

        private static void Validate(string name, string title)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("نام (Name) الزامی است");
            if (string.IsNullOrWhiteSpace(title))
                throw new BadRequestException("عنوان (Title) الزامی است");
        }

        /// <summary>
        /// بررسی اینکه آیا candidateId زیرمجموعه rootId هست (با پیمایش به بالا از candidate تا ریشه)
        /// </summary>
        private async Task<bool> IsDescendantAsync(int candidateId, int rootId)
        {
            var currentId = (int?)candidateId;
            var visited = new HashSet<int>();

            while (currentId.HasValue && visited.Add(currentId.Value))
            {
                if (currentId.Value == rootId)
                    return true;

                var current = await _repository.Query()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == currentId.Value);

                currentId = current?.ParentId;
            }

            return false;
        }

        /// <summary>
        /// تبدیل Code متنی به int (ستون دیتابیس int است؛ مقدار خالی یا غیرعددی → 0)
        /// </summary>
        private static int ParseCode(string? code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return 0;
            return int.TryParse(code.Trim(), out var value) ? value : 0;
        }
    }
}