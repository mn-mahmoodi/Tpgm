using AutoMapper;

using Application.DTOs.ActivityReport;

using Core.Entities.ActivityReport;

namespace Application.Mappings
{
    public class ActivityReportAttributeProfile : Profile
    {
        public ActivityReportAttributeProfile()
        {
            // ===== انتساب (ReportType + Scope با تنظیمات چیدمان) =====
            CreateMap<ActivityReportAttributeAssignmentEntity, AttributeAssignmentDto>()
                .ForMember(d => d.ReportTypeTitle, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null))
                .ForMember(d => d.ScopeTitle, o => o.MapFrom(s => s.Scope != null ? s.Scope.Title : null));

            CreateMap<ActivityReportAttributeEntity, ActivityReportAttributeDto>()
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

            CreateMap<CreateAttributeAssignmentDto, ActivityReportAttributeAssignmentEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.AttributeId, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore())
                .ForMember(d => d.ReportType, o => o.Ignore())
                .ForMember(d => d.Scope, o => o.Ignore());

            CreateMap<CreateActivityReportAttributeDto, ActivityReportAttributeEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Values, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore())
                .ForMember(d => d.Assignments, o => o.Ignore());
        }
    }
}
