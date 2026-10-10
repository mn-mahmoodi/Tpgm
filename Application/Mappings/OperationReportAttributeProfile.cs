using AutoMapper;

using Application.DTOs.OperationReport;

using Core.Entities.OperationReport;

namespace Application.Mappings
{
    public class OperationReportAttributeProfile : Profile
    {
        public OperationReportAttributeProfile()
        {
            // ===== انتساب (ReportType + Scope با تنظیمات چیدمان) =====
            CreateMap<OperationReportAttributeAssignmentEntity, AttributeAssignmentDto>()
                .ForMember(d => d.ReportTypeTitle, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null))
                .ForMember(d => d.ScopeTitle, o => o.MapFrom(s => s.Scope != null ? s.Scope.Title : null));

            CreateMap<OperationReportAttributeEntity, OperationReportAttributeDto>()
                .ForMember(d => d.RequirementTypeName, o => o.MapFrom(s => s.RequirementType != null ? s.RequirementType.Title : null))
                .ForMember(d => d.AssetName, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null))
                .ForMember(d => d.FieldTypeName, o => o.MapFrom(s => s.FieldType != null ? s.FieldType.Title : null))
                .ForMember(d => d.MaintenanceActivityName, o => o.MapFrom(s => s.MaintenanceActivity != null ? s.MaintenanceActivity.Name : null))
                .ForMember(d => d.AllowedStatusName, o => o.MapFrom(s => s.AllowedStatus != null ? s.AllowedStatus.Title : null))
                .ForMember(d => d.Assignments, o => o.MapFrom(s => s.Assignments
                    .Where(x => !x.IsDeleted)
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.ScopeId)
                    .ToList()));

            CreateMap<CreateAttributeAssignmentDto, OperationReportAttributeAssignmentEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.AttributeId, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore())
                .ForMember(d => d.ReportType, o => o.Ignore())
                .ForMember(d => d.Scope, o => o.Ignore());

            CreateMap<CreateOperationReportAttributeDto, OperationReportAttributeEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Values, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore())
                .ForMember(d => d.Assignments, o => o.Ignore());
        }
    }
}
