using Application.DTOs.ActivityReport;
using Application.DTOs.ActivityReport.Application.DTOs.ActivityReport;
using Application.DTOs.Maintenance;
using AutoMapper;
using Core.Entities.ActivityReport;
using Core.Entities.Maintenance;
using Core.Enums;

namespace Application.Mappings
{
    public class ActivityReportProfile : Profile
    {
        public ActivityReportProfile(IEnumLabelProvider labels)
        {
            // =========================================================
            //  ActivityReportType
            // =========================================================

            CreateMap<ActivityReportTypeEntity, ActivityReportTypeDto>()
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null))
                .ForMember(d => d.PermissionName, o => o.MapFrom(s => s.Permission != null ? s.Permission.Name : null));

            CreateMap<ActivityReportTypeEntity, ActivityReportTypeListDto>()
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null));

            CreateMap<ActivityReportTypeCreateDto, ActivityReportTypeEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Reports, o => o.Ignore())
                .ForMember(d => d.AttributeAssignments, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.Permission, o => o.Ignore());

            CreateMap<ActivityReportTypeUpdateDto, ActivityReportTypeEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.TypeKey, o => o.Ignore()) // معمولاً تغییر نمی‌کند
                .ForMember(d => d.Reports, o => o.Ignore())
                .ForMember(d => d.AttributeAssignments, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.Permission, o => o.Ignore());

            // =========================================================
            //  ActivityReport
            // =========================================================

            CreateMap<ActivityReportEntity, ActivityReportDto>()
                .ForMember(d => d.ReportTypeTitle, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null))
                .ForMember(d => d.ReportTypeKey, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.TypeKey : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.ShiftTypeName, o => o.MapFrom(s =>
                    s.ShiftType.HasValue ? labels.GetTitle(s.ShiftType.Value) : null))
                .ForMember(d => d.CreatedByName, o => o.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.UserName : null))
                .ForMember(d => d.ApprovedByName, o => o.MapFrom(s => s.ApprovedBy != null ? s.ApprovedBy.UserName : null));

            CreateMap<ActivityReportEntity, ActivityReportListDto>()
                .ForMember(d => d.ReportTypeTitle, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.ShiftTypeName, o => o.MapFrom(s =>
                    s.ShiftType.HasValue ? labels.GetTitle(s.ShiftType.Value) : null))
                .ForMember(d => d.CreatedByName, o => o.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.UserName : null))
                .ForMember(d => d.ApprovedByName, o => o.MapFrom(s => s.ApprovedBy != null ? s.ApprovedBy.UserName : null));

            CreateMap<ActivityReportCreateDto, ActivityReportEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IsApproved, o => o.MapFrom(_ => false))
                .ForMember(d => d.ApprovedDate, o => o.Ignore())
                .ForMember(d => d.ApprovedById, o => o.Ignore())
                .ForMember(d => d.ReportType, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.ApprovedBy, o => o.Ignore())
                .ForMember(d => d.VisibilityChangedBy, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatusHistories, o => o.Ignore())
                .ForMember(d => d.Attachments, o => o.Ignore());

            CreateMap<ActivityReportUpdateDto, ActivityReportEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ReportTypeId, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnitId, o => o.Ignore())
                .ForMember(d => d.IsApproved, o => o.Ignore())
                .ForMember(d => d.ApprovedDate, o => o.Ignore())
                .ForMember(d => d.ApprovedById, o => o.Ignore())
                .ForMember(d => d.ReportType, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.ApprovedBy, o => o.Ignore())
                .ForMember(d => d.VisibilityChangedBy, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatusHistories, o => o.Ignore())
                .ForMember(d => d.Attachments, o => o.Ignore());

            // =========================================================
            //  ActivityReportAttribute
            // =========================================================

            CreateMap<ActivityReportAttributeEntity, ActivityReportAttributeDto>()
                .ForMember(d => d.TypeName, o => o.MapFrom(s => labels.GetTitle(s.Type)))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.MaintenanceActivityTitle, o => o.MapFrom(s =>
                    s.MaintenanceActivity != null ? s.MaintenanceActivity.Title : null))
                .ForMember(d => d.StatusTypeName, o => o.MapFrom(s => s.StatusType != null ? s.StatusType.Title : null))
                .ForMember(d => d.FieldTypeName, o => o.MapFrom(s =>
                    s.FieldType.HasValue ? labels.GetTitle(s.FieldType.Value) : null))
                .ForMember(d => d.Assignments, o => o.MapFrom(s =>
                    s.Assignments.Where(a => !a.IsDeleted).OrderBy(a => a.DisplayOrder).ToList()));

            CreateMap<ActivityReportAttributeEntity, ActivityReportAttributeListDto>()
                .ForMember(d => d.TypeName, o => o.MapFrom(s => labels.GetTitle(s.Type)))
                .ForMember(d => d.FieldTypeName, o => o.MapFrom(s =>
                    s.FieldType.HasValue ? labels.GetTitle(s.FieldType.Value) : null));

            CreateMap<ActivityReportAttributeCreateDto, ActivityReportAttributeEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.StatusType, o => o.Ignore())
                .ForMember(d => d.Assignments, o => o.Ignore())
                .ForMember(d => d.Values, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore());

            // =========================================================
            //  ActivityReportAttributeAssignment
            // =========================================================

            CreateMap<ActivityReportAttributeAssignmentEntity, ActivityReportAttributeAssignmentDto>()
                .ForMember(d => d.AttributeTitle, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.Title : null))
                .ForMember(d => d.ReportTypeTitle, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null))
                .ForMember(d => d.ScopeTitle, o => o.MapFrom(s => s.Scope != null ? s.Scope.Title : null));

            CreateMap<ActivityReportAttributeAssignmentCreateDto, ActivityReportAttributeAssignmentEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.AttributeId, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore())
                .ForMember(d => d.ReportType, o => o.Ignore())
                .ForMember(d => d.Scope, o => o.Ignore());

            // =========================================================
            //  ActivityReportAttributeValue
            // =========================================================

            CreateMap<ActivityReportAttributeValueEntity, ActivityReportAttributeValueDto>()
                .ForMember(d => d.AttributeKey, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.AttributeKey : null))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.Title : null))
                .ForMember(d => d.Type, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.Type : default))
                .ForMember(d => d.FieldType, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.FieldType : null))
                .ForMember(d => d.RequiresNote, o => o.MapFrom(s => s.Attribute != null && s.Attribute.RequiresNote))
                .ForMember(d => d.RequiresPerformedFlag, o => o.MapFrom(s => s.Attribute != null && s.Attribute.RequiresPerformedFlag))
                .ForMember(d => d.IsRequired, o => o.MapFrom(s => s.Attribute != null && s.Attribute.IsRequired));

            CreateMap<ActivityReportAttributeValueCreateDto, ActivityReportAttributeValueEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ActivityReportId, o => o.Ignore())
                .ForMember(d => d.ActivityReport, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore())
                .ForMember(d => d.ChecklistResults, o => o.Ignore())
                // Snapshotها معمولاً در سرویس پر می‌شوند
                .ForMember(d => d.ScopeId, o => o.Ignore())
                .ForMember(d => d.DisplayOrder, o => o.Ignore())
                .ForMember(d => d.GridCols, o => o.Ignore())
                .ForMember(d => d.GridRows, o => o.Ignore())
                .ForMember(d => d.GridBreakBefore, o => o.Ignore())
                .ForMember(d => d.GridMobileFullWidth, o => o.Ignore());

            CreateMap<ActivityReportAttributeValueUpdateDto, ActivityReportAttributeValueEntity>()
                .ForMember(d => d.ActivityReportId, o => o.Ignore())
                .ForMember(d => d.ActivityReport, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore())
                .ForMember(d => d.ChecklistResults, o => o.Ignore())
                .ForMember(d => d.ScopeId, o => o.Ignore())
                .ForMember(d => d.DisplayOrder, o => o.Ignore())
                .ForMember(d => d.GridCols, o => o.Ignore())
                .ForMember(d => d.GridRows, o => o.Ignore())
                .ForMember(d => d.GridBreakBefore, o => o.Ignore())
                .ForMember(d => d.GridMobileFullWidth, o => o.Ignore());
        }
    }
}