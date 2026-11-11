using Application.DTOs.ActivityReport;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Enums;

namespace Application.Mappings
{
    public class ActivityReportTypeProfile : Profile
    {
        public ActivityReportTypeProfile()
        {
            CreateMap<ActivityReportTypeEntity, ActivityReportTypeDto>()
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null))
                .ForMember(d => d.PermissionName, o => o.MapFrom(s => s.Permission != null ? s.Permission.Name : null));

            CreateMap<CreateActivityReportTypeDto, ActivityReportTypeEntity>()
                .ForMember(d => d.Reports, o => o.Ignore())
                .ForMember(d => d.AttributeAssignments, o => o.Ignore());
        }
    }

    public class ActivityReportAttributeProfile : Profile
    {
        public ActivityReportAttributeProfile(IEnumLabelProvider labels)
        {
            // Assignment → AttributeAssignmentDto
            CreateMap<ActivityReportAttributeAssignmentEntity, AttributeAssignmentDto>()
                .ForMember(d => d.ReportTypeTitle, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null))
                .ForMember(d => d.ScopeTitle, o => o.MapFrom(s => s.Scope != null ? s.Scope.Title : null));

            // Attribute → AttributeDto
            CreateMap<ActivityReportAttributeEntity, ActivityReportAttributeDto>()
                .ForMember(d => d.RequirementTypeName, o => o.MapFrom(s => labels.GetTitle(s.RequirementType)))
                .ForMember(d => d.AssetName, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null))
                .ForMember(d => d.FieldTypeName, o => o.MapFrom(s =>
                    s.FieldType.HasValue ? labels.GetTitle(s.FieldType.Value) : null))
                .ForMember(d => d.MaintenanceActivityName, o => o.MapFrom(s =>
                    s.MaintenanceActivity != null ? s.MaintenanceActivity.Name : null))
                .ForMember(d => d.AllowedStatusName, o => o.MapFrom(s => s.AllowedStatus != null ? s.AllowedStatus.Title : null))
                .ForMember(d => d.Assignments, o => o.MapFrom(s => s.Assignments
                    .Where(x => !x.IsDeleted)
                    .OrderBy(x => x.DisplayOrder)
                    .ThenBy(x => x.ScopeId)
                    .ToList()))
                .ForMember(d => d.Checklists, o => o.MapFrom(s => s.ChecklistAssignments
                    .Where(ca => !ca.IsDeleted && ca.IsActive)
                    .OrderBy(ca => ca.SortOrder)
                    .ToList()));

            // Create DTOs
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
                .ForMember(d => d.AllowedStatus, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore());
        }
    }

    public class ActivityReportProfile : Profile
    {
        public ActivityReportProfile(IEnumLabelProvider labels)
        {
            // ===== ActivityReport → ActivityReportDto =====
            CreateMap<ActivityReportEntity, ActivityReportDto>()
                .ForMember(d => d.ReportTypeName, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null))
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null))
                .ForMember(d => d.ShiftName, o => o.MapFrom(s => s.Shift != null ? s.Shift.Title : null))
                .ForMember(d => d.ShiftTypeName, o => o.MapFrom(s =>
                    s.ShiftType.HasValue ? labels.GetTitle(s.ShiftType.Value) : null))
                .ForMember(d => d.ShiftEngineerName, o => o.MapFrom(s =>
                    s.ShiftEngineer != null ? s.ShiftEngineer.UserName : null))
                .ForMember(d => d.ApprovedByName, o => o.MapFrom(s =>
                    s.ApprovedBy != null ? s.ApprovedBy.UserName : null));

            // ===== ActivityReportItem =====
            CreateMap<ActivityReportItemEntity, ActivityReportItemDto>()
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null));

            // ===== ActivityReportAttributeValue =====
            CreateMap<ActivityReportAttributeValueEntity, ActivityReportAttributeValueDto>()
                .ForMember(d => d.AttributeKey, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.AttributeKey : null))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.Title : null))
                .ForMember(d => d.ChecklistResults, o => o.MapFrom(s => s.ChecklistResults));

            // ===== Create =====
            CreateMap<CreateActivityReportDto, ActivityReportEntity>()
                .ForMember(d => d.ReportItems, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore())
                .ForMember(d => d.Attachments, o => o.Ignore())
                .ForMember(d => d.ReportType, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.ShiftEngineer, o => o.Ignore())
                .ForMember(d => d.ApprovedBy, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore());

            CreateMap<CreateActivityReportItemDto, ActivityReportItemEntity>()
                .ForMember(d => d.ActivityReport, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore());

            CreateMap<CreateActivityReportAttributeValueDto, ActivityReportAttributeValueEntity>()
                .ForMember(d => d.ChecklistResults, o => o.Ignore())
                .ForMember(d => d.ActivityReport, o => o.Ignore())
                .ForMember(d => d.ActivityReportItem, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore());

            // ===== Update =====
            CreateMap<UpdateActivityReportDto, ActivityReportEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreateDate, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.ModifyDate, o => o.Ignore())
                .ForMember(d => d.ModifiedBy, o => o.Ignore())
                .ForMember(d => d.ReportItems, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore())
                .ForMember(d => d.Attachments, o => o.Ignore())
                .ForMember(d => d.ReportType, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.ShiftEngineer, o => o.Ignore())
                .ForMember(d => d.ApprovedBy, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore());

            CreateMap<UpdateActivityReportItemDto, ActivityReportItemEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ActivityReportId, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore());

            // ===== List =====
            CreateMap<ActivityReportEntity, ActivityReportListDto>()
                .ForMember(d => d.ShiftTypeName, o => o.MapFrom(s =>
                    s.ShiftType.HasValue ? labels.GetTitle(s.ShiftType.Value) : null))
                .ForMember(d => d.ShiftName, o => o.MapFrom(s => s.Shift != null ? s.Shift.Title : null))
                .ForMember(d => d.ShiftTypeTitle, o => o.MapFrom(s =>
                    s.ShiftType.HasValue ? labels.GetTitle(s.ShiftType.Value) : null))
                .ForMember(d => d.ShiftTitle, o => o.MapFrom(s => s.Shift != null ? s.Shift.Title : null))
                .ForMember(d => d.ShiftFullTitle, o => o.MapFrom(s =>
                    s.ShiftType.HasValue
                        ? s.Shift != null ? s.Shift.Title : null + " " + labels.GetTitle(s.ShiftType.Value)
                        : s.Shift != null ? s.Shift.Title : null))
                .ForMember(d => d.ShiftEngineerName, o => o.MapFrom(s =>
                    s.ShiftEngineer != null && s.ShiftEngineer.People != null
                        ? s.ShiftEngineer.People.Name + " " + s.ShiftEngineer.People.LastName
                        : (s.ShiftEngineer != null ? s.ShiftEngineer.UserName : null)));
        }
    }
}