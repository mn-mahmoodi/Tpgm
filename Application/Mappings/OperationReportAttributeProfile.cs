using AutoMapper;

using Application.DTOs.OperationReport;

using Core.Entities.OperationReport;

namespace Application.Mappings
{
    public class OperationReportAttributeProfile : Profile
    {
        public OperationReportAttributeProfile()
        {
            CreateMap<OperationReportAttributeEntity, OperationReportAttributeDto>()
                .ForMember(d => d.RequirementTypeName, o => o.MapFrom(s => s.RequirementType != null ? s.RequirementType.Title : null))
                .ForMember(d => d.ScopeName, o => o.MapFrom(s => s.Scope != null ? s.Scope.Title : null))
                .ForMember(d => d.AssetName, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.VisitTypeName, o => o.MapFrom(s => s.VisitType != null ? s.VisitType.Title : null))
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null))
                .ForMember(d => d.FieldTypeName, o => o.MapFrom(s => s.FieldType != null ? s.FieldType.Title : null))
                .ForMember(d => d.MaintenanceActivityName, o => o.MapFrom(s => s.MaintenanceActivity != null ? s.MaintenanceActivity.Name : null))
                .ForMember(d => d.AllowedStatusName, o => o.MapFrom(s => s.AllowedStatus != null ? s.AllowedStatus.Title : null))
                .ForMember(d => d.ReportTypeName, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null));

            CreateMap<CreateOperationReportAttributeDto, OperationReportAttributeEntity>()
                .ForMember(d => d.Values, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore());
        }
    }
}
