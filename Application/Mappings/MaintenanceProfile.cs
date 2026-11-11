using Application.DTOs.Maintenance;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Entities.Maintenance;
using Core.Enums;

namespace Application.Mappings
{
    public class MaintenanceProfile : Profile
    {
        public MaintenanceProfile(IEnumLabelProvider labels)
        {
            // ===== MaintenanceActivity =====
            CreateMap<MaintenanceActivityEntity, MaintenanceActivityDto>()
                .ForMember(d => d.ActivityTypeName, o => o.MapFrom(s =>
                    s.ActivityType.HasValue ? labels.GetTitle(s.ActivityType.Value) : null))
                .ForMember(d => d.TaskTypeName, o => o.MapFrom(s =>
                    s.TaskType.HasValue ? labels.GetTitle(s.TaskType.Value) : null))
                .ForMember(d => d.CriticalityName, o => o.MapFrom(s =>
                    s.Criticality.HasValue ? labels.GetTitle(s.Criticality.Value) : null))
                .ForMember(d => d.TriggerTypeName, o => o.MapFrom(s =>
                    s.TriggerType.HasValue ? labels.GetTitle(s.TriggerType.Value) : null))
                .ForMember(d => d.RequiredSkillLevelName, o => o.MapFrom(s =>
                    s.RequiredSkillLevel.HasValue ? labels.GetTitle(s.RequiredSkillLevel.Value) : null))
                .ForMember(d => d.ExecutionLevelName, o => o.MapFrom(s =>
                    s.ExecutionLevel.HasValue ? labels.GetTitle(s.ExecutionLevel.Value) : null))
                .ForMember(d => d.SourceActivityName, o => o.MapFrom(s =>
                    s.SourceActivity != null ? s.SourceActivity.Name : null))
                .ForMember(d => d.Assignments, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).OrderBy(x => x.SortOrder).ToList()))
                .ForMember(d => d.AssignmentId, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => (int?)x.Id).FirstOrDefault()))
                .ForMember(d => d.AssetId, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => x.AssetId).FirstOrDefault()))
                .ForMember(d => d.CatalogId, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => x.CatalogId).FirstOrDefault()))
                .ForMember(d => d.TriggerTypeIdSnapshot, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => (int?)x.TriggerTypeId).FirstOrDefault()))
                .ForMember(d => d.IntervalValue, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => x.IntervalValue).FirstOrDefault()))
                .ForMember(d => d.IntervalUnitId, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => x.IntervalUnitId).FirstOrDefault()))
                .ForMember(d => d.IntervalOperatingHours, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => x.IntervalOperatingHours).FirstOrDefault()))
                .ForMember(d => d.IntervalCycles, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => x.IntervalCycles).FirstOrDefault()))
                .ForMember(d => d.ConditionCriteria, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => x.ConditionCriteria).FirstOrDefault()))
                .ForMember(d => d.EventTypeId, o => o.MapFrom(s =>
                    s.Assignments.Where(x => !x.IsDeleted).Select(x => x.EventTypeId).FirstOrDefault()))
                .ForMember(d => d.RiskLevel, o => o.Ignore())
                .ForMember(d => d.RiskLevelName, o => o.Ignore());

            CreateMap<MaintenanceActivityDto, MaintenanceActivityEntity>()
                .ForMember(d => d.Assignments, o => o.Ignore())
                .ForMember(d => d.SourceActivity, o => o.Ignore())
                .ForMember(d => d.InheritedActivities, o => o.Ignore())
                .ForMember(d => d.Requirements, o => o.Ignore())
                .ForMember(d => d.Results, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore());

            // ===== MaintenanceActivityAssignment =====
            CreateMap<MaintenanceActivityAssignmentEntity, MaintenanceActivityAssignmentDto>()
                .ForMember(d => d.MaintenanceActivityName, o => o.MapFrom(s =>
                    s.MaintenanceActivity != null ? s.MaintenanceActivity.Name : null));

            CreateMap<CreateMaintenanceActivityAssignmentDto, MaintenanceActivityAssignmentEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityId, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.CatalogCategory, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.EventType, o => o.Ignore());

            CreateMap<MaintenanceActivityAssignmentDto, MaintenanceActivityAssignmentEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityId, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.CatalogCategory, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.EventType, o => o.Ignore());

            // ===== MaintenanceEventType =====
            CreateMap<MaintenanceEventTypeEntity, MaintenanceEventTypeDto>();

            // ===== MaintenanceActivityResult =====
            CreateMap<MaintenanceActivityResultEntity, MaintenanceActivityResultDto>()
                .ForMember(d => d.MaintenanceActivityName, o => o.MapFrom(s =>
                    s.MaintenanceActivity != null ? s.MaintenanceActivity.Name : null))
                .ForMember(d => d.ActivityCode, o => o.MapFrom(s =>
                    s.MaintenanceActivity != null ? s.MaintenanceActivity.ActivityCode : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetName, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.SourceTypeName, o => o.MapFrom(s => labels.GetTitle(s.SourceType)))
                .ForMember(d => d.ResultStatusName, o => o.MapFrom(s => labels.GetTitle(s.ResultStatus)))
                .ForMember(d => d.PreviousStatusValueName, o => o.MapFrom(s =>
                    s.PreviousStatusValue.HasValue ? labels.GetTitle(s.PreviousStatusValue.Value) : null))
                .ForMember(d => d.NewStatusValueName, o => o.MapFrom(s =>
                    s.NewStatusValue.HasValue ? labels.GetTitle(s.NewStatusValue.Value) : null))
                .ForMember(d => d.PerformedByName, o => o.MapFrom(s =>
                    s.PerformedBy != null ? s.PerformedBy.UserName : null))
                .ForMember(d => d.VerifiedByName, o => o.MapFrom(s =>
                    s.VerifiedBy != null ? s.VerifiedBy.UserName : null));

            CreateMap<CreateMaintenanceActivityResultDto, MaintenanceActivityResultEntity>()
                .ForMember(d => d.NewStatusValue, o => o.MapFrom(s => s.NewAssetStatus))
                .ForMember(d => d.PartUsages, o => o.Ignore())
                .ForMember(d => d.PersonnelUsages, o => o.Ignore())
                .ForMember(d => d.Attribute, o => o.Ignore())
                .ForMember(d => d.ChecklistResults, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.AssetStatusHistory, o => o.Ignore())
                .ForMember(d => d.PerformedBy, o => o.Ignore())
                .ForMember(d => d.VerifiedBy, o => o.Ignore());

            // Part / Personnel usages
            CreateMap<MaintenancePartUsageEntity, MaintenancePartUsageDto>()
                .ForMember(d => d.CatalogName, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.SerialNumber, o => o.MapFrom(s =>
                    s.SerialAsset != null ? s.SerialAsset.SerialNumber : null));

            CreateMap<CreateMaintenancePartUsageDto, MaintenancePartUsageEntity>()
                .ForMember(d => d.SerialAssetId, o => o.Ignore())
                .ForMember(d => d.SerialAsset, o => o.Ignore())
                .ForMember(d => d.WorkOrderId, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityResultId, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityResult, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore());

            CreateMap<MaintenancePersonnelUsageEntity, MaintenancePersonnelUsageDto>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.UserName : null))
                .ForMember(d => d.Role, o => o.MapFrom(s => s.Role != null ? s.Role.Name : null));

            CreateMap<CreateMaintenancePersonnelUsageDto, MaintenancePersonnelUsageEntity>()
                .ForMember(d => d.RoleId, o => o.Ignore())
                .ForMember(d => d.Role, o => o.Ignore())
                .ForMember(d => d.WorkOrderId, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityResultId, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityResult, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore());
        }
    }
}