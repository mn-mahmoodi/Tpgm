using AutoMapper;
using Application.DTOs.Maintenance;
using Application.DTOs.WorkOrder;
using Core.Entities;

namespace Application.Mappings
{
    public class MaintenanceActivityResultProfile : Profile
    {
        public MaintenanceActivityResultProfile()
        {
            CreateMap<MaintenanceActivityResultEntity, MaintenanceActivityResultDto>()
                .ForMember(d => d.MaintenanceActivityName, o => o.MapFrom(s => s.MaintenanceActivity != null ? s.MaintenanceActivity.Name : null))
                .ForMember(d => d.ActivityCode, o => o.MapFrom(s => s.MaintenanceActivity != null ? s.MaintenanceActivity.ActivityCode : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetName, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.SourceTypeName, o => o.MapFrom(s => s.SourceType != null ? s.SourceType.Title : null))
                .ForMember(d => d.ResultStatusName, o => o.MapFrom(s => s.ResultStatus != null ? s.ResultStatus.Title : null))
                .ForMember(d => d.PreviousAssetStatusName, o => o.MapFrom(s => s.PreviousAssetStatus != null ? s.PreviousAssetStatus.Title : null))
                .ForMember(d => d.NewAssetStatusName, o => o.MapFrom(s => s.NewAssetStatus != null ? s.NewAssetStatus.Title : null))
                .ForMember(d => d.PerformedByName, o => o.MapFrom(s => s.PerformedBy != null ? s.PerformedBy.UserName : null))
                .ForMember(d => d.VerifiedByName, o => o.MapFrom(s => s.VerifiedBy != null ? s.VerifiedBy.UserName : null));

            CreateMap<MaintenancePartUsageEntity, MaintenancePartUsageDto>()
                .ForMember(d => d.CatalogName, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null));

            CreateMap<MaintenancePersonnelUsageEntity, MaintenancePersonnelUsageDto>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.UserName : null));

            CreateMap<CreateMaintenanceActivityResultDto, MaintenanceActivityResultEntity>()
                .ForMember(d => d.PartUsages, o => o.Ignore())
                .ForMember(d => d.PersonnelUsages, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore());

            CreateMap<CreateMaintenancePartUsageDto, MaintenancePartUsageEntity>();
            CreateMap<CreateMaintenancePersonnelUsageDto, MaintenancePersonnelUsageEntity>();

            // ===== دستور کار (حفظ نقشه موجود — خارج از متن Spec، برای WorkOrders =====
            CreateMap<WorkOrderEntity, WorkOrderDto>()
                .ForMember(d => d.TaskCount,
                    o => o.MapFrom(s => s.Tasks.Count))
                .ForMember(d => d.StatusName,
                    o => o.MapFrom(s => s.Status == null ? null : s.Status.Title))
                .ForMember(d => d.PriorityName,
                    o => o.MapFrom(s => s.Priority == null ? null : s.Priority.Title))
                .ForMember(d => d.AssetTitle,
                    o => o.MapFrom(s => s.Asset == null ? null : s.Asset.Title));
        }
    }
}
