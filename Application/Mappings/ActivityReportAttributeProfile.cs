using AutoMapper;
using Application.DTOs.ActivityReport;
using Application.DTOs.Checklist;
using Core.Entities;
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

            // ⭐ نگاشت صریح Assignment → ChecklistDto
            // این نگاشت جایگزین نگاشت ناقص MaintenanceChecklistEntity → ChecklistDto می‌شود
            CreateMap<MaintenanceChecklistAssignmentEntity, ChecklistDto>()
                // اگر ChecklistDto از BaseDto ارث می‌برد:
                .ForMember(d => d.Id, o => o.MapFrom(s => s.MaintenanceChecklistId))
                // فیلدهای ChecklistDto — این‌ها را با فیلدهای واقعی ChecklistDto هم‌تراز کنید:
                .ForMember(d => d.Text, o => o.MapFrom(s => s.MaintenanceChecklist != null ? s.MaintenanceChecklist.Text : null));
            // اگر ChecklistDto فیلدهای دیگری مثل ChecklistTypeId، IsRequired و غیره دارد، اینجا اضافه کنید:
            // .ForMember(d => d.ChecklistTypeId, o => o.MapFrom(s => s.MaintenanceChecklist != null ? s.MaintenanceChecklist.ChecklistTypeId : null))
            // ...

            // ===== Attribute → DTO =====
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
                    .ToList()))
                // ⭐ استفاده از نگاشت Assignment → ChecklistDto (نه Entity → DTO)
                .ForMember(d => d.Checklists, o => o.MapFrom(s => s.ChecklistAssignments
                    .Where(ca => !ca.IsDeleted && ca.IsActive)
                    .OrderBy(ca => ca.SortOrder)
                    .ToList()));

            // ===== Create DTO → Entity =====
            CreateMap<CreateAttributeAssignmentDto, ActivityReportAttributeAssignmentEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.AttributeId, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore())
                .ForMember(d => d.ReportType, o => o.Ignore())
                .ForMember(d => d.Scope, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore());

            CreateMap<CreateActivityReportAttributeDto, ActivityReportAttributeEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Values, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore())
                .ForMember(d => d.Assignments, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore())
                .ForMember(d => d.RequirementType, o => o.Ignore())
                .ForMember(d => d.FieldType, o => o.Ignore())
                .ForMember(d => d.AllowedStatus, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore());
        }
    }
}