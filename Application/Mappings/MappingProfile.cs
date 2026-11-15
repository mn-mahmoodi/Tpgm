using Application.DTOs;
using Application.DTOs.Common;
using AutoMapper;
using Core.Entities;

namespace Application.Mappings
{
    /// <summary>
    /// این کلاس فقط برای سازگاری با `AddAutoMapper(typeof(MappingProfile))` نگه داشته شده.
    /// سرویس‌ها به‌تفکیک در فایل‌های دیگر تعریف شده‌اند. اگر خواستید، Program.cs را به
    /// `AddAutoMapper(typeof(CommonProfile))` تغییر دهید و این فایل را حذف کنید.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile() {

            // Generic base
            // ⭐ ۱. پیکربندی پایه برای BaseEntity به BaseDto
            CreateMap<BaseEntity, BaseDto>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src =>
                    src.CreatedBy != null ? src.CreatedBy.UserName : null))
                .ForMember(dest => dest.CreatedByPeopleName, opt => opt.MapFrom(src =>
                    src.CreatedBy != null && src.CreatedBy.People != null
                        ? src.CreatedBy.People.Name + " " + src.CreatedBy.People.LastName
                        : null))
                .ForMember(dest => dest.ModifiedByName, opt => opt.MapFrom(src =>
                    src.ModifiedBy != null ? src.ModifiedBy.UserName : null))
                .ForMember(dest => dest.ModifiedByPeopleName, opt => opt.MapFrom(src =>
                    src.ModifiedBy != null && src.ModifiedBy.People != null
                        ? src.ModifiedBy.People.Name + " " + src.ModifiedBy.People.LastName
                        : null));

            // ⭐ ۲. استفاده از Include برای اعمال این تنظیمات به تمام مپینگ‌های فرزند
            CreateMap(typeof(BaseEntity<>), typeof(BaseDto<>))
                .Include(typeof(BaseEntity), typeof(BaseDto))
                .ForMember("Id", opt => opt.MapFrom("Id"));

            //CreateMap(typeof(BaseEntity<>), typeof(BaseDto<>)).ForMember("Id", opt => opt.MapFrom("Id"));

            // Attachment
            CreateMap<AttachmentEntity, AttachmentDto>();
            CreateMap<AttachmentDto, AttachmentEntity>()
                .ForMember(d => d.SourceAttachmentId, o => o.Ignore())
                .ForMember(d => d.IsInherited, o => o.Ignore())
                .ForMember(d => d.IsOverridden, o => o.Ignore());

            // FiscalYear
            CreateMap<FiscalYearEntity, FiscalYearDto>();
            CreateMap<FiscalYearDto, FiscalYearEntity>();

            // Location (Type is enum → auto-maps)
            CreateMap<LocationEntity, LocationDto>();
            CreateMap<LocationDto, LocationEntity>()
                .ForMember(d => d.Warehouse, o => o.Ignore())
                .ForMember(d => d.Parent, o => o.Ignore())
                .ForMember(d => d.ChildLocations, o => o.Ignore())
                .ForMember(d => d.Assets, o => o.Ignore())
                .ForMember(d => d.InventoryBalances, o => o.Ignore())
                .ForMember(d => d.CostCenters, o => o.Ignore());

            // SystemEnum
            CreateMap<SystemEnumEntity, SystemEnumDto>();
            CreateMap<SystemEnumDto, SystemEnumEntity>()
                .ForMember(d => d.Parent, o => o.Ignore())
                .ForMember(d => d.Children, o => o.Ignore());

            CreateMap<SystemEnumEntity, SystemEnumTreeDto>()
                .ForMember(d => d.Code, o => o.MapFrom(s => s.Code == 0 ? (string?)null : s.Code.ToString()))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title ?? string.Empty))
                .ForMember(d => d.Children, o => o.Ignore());

            CreateMap<SystemEnumEntity, SystemEnumDetailDto>()
                .ForMember(d => d.Code, o => o.MapFrom(s => s.Code == 0 ? (string?)null : s.Code.ToString()))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title ?? string.Empty));

            CreateMap<CreateSystemEnumDto, SystemEnumEntity>()
                .ForMember(d => d.Code, o => o.MapFrom(s => ParseCode(s.Code)))
                .ForMember(d => d.Parent, o => o.Ignore())
                .ForMember(d => d.Children, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore());

        }
        private static int ParseCode(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return 0;
            return int.TryParse(code.Trim(), out var value) ? value : 0;
        }

    }
}

