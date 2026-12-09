using Application.DTOs.Maintenance;
using Application.DTOs.WorkOrder;
using AutoMapper;
using Core.Entities;
using Core.Entities.Maintenance;
using Core.Entities.WorkOrder;
using Core.Enums;

namespace Application.Mappings
{
    public class MaintenanceProfile : Profile
    {
        public MaintenanceProfile(IEnumLabelProvider labels)
        {
            // =========================================================
            //  Ticket
            // =========================================================

            CreateMap<TicketEntity, TicketDto>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => labels.GetTitle(s.Category)))
                .ForMember(d => d.PriorityName, o => o.MapFrom(s => labels.GetTitle(s.Priority)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.AssignedToName, o => o.MapFrom(s => s.AssignedTo != null ? s.AssignedTo.UserName : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.WorkOrderNumber, o => o.MapFrom(s => s.WorkOrder != null ? s.WorkOrder.WorkOrderNumber : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null));

            CreateMap<TicketEntity, TicketListDto>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => labels.GetTitle(s.Category)))
                .ForMember(d => d.PriorityName, o => o.MapFrom(s => labels.GetTitle(s.Priority)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssignedToName, o => o.MapFrom(s => s.AssignedTo != null ? s.AssignedTo.UserName : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null));

            CreateMap<TicketCreateDto, TicketEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Status, o => o.MapFrom(_ => TicketStatus.New))
                .ForMember(d => d.AssignedTo, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.WorkflowInstance, o => o.Ignore());

            CreateMap<TicketUpdateDto, TicketEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnitId, o => o.Ignore())
                .ForMember(d => d.AssignedTo, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.WorkflowInstance, o => o.Ignore());

            // =========================================================
            //  WorkOrder
            // =========================================================

            CreateMap<WorkOrderEntity, WorkOrderDto>()
                .ForMember(d => d.WorkOrderReasonName, o => o.MapFrom(s => labels.GetTitle(s.WorkOrderReason)))
                .ForMember(d => d.MaintenanceTypeName, o => o.MapFrom(s =>
                    s.MaintenanceType.HasValue ? labels.GetTitle(s.MaintenanceType.Value) : null))
                .ForMember(d => d.PriorityName, o => o.MapFrom(s => labels.GetTitle(s.Priority)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.ConditionBeforeName, o => o.MapFrom(s =>
                    s.ConditionBefore.HasValue ? labels.GetTitle(s.ConditionBefore.Value) : null))
                .ForMember(d => d.ConditionAfterName, o => o.MapFrom(s =>
                    s.ConditionAfter.HasValue ? labels.GetTitle(s.ConditionAfter.Value) : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.SupervisorName, o => o.MapFrom(s => s.Supervisor != null ? s.Supervisor.UserName : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.TaskCount, o => o.MapFrom(s => s.Tasks.Count(t => !t.IsDeleted)))
                .ForMember(d => d.SourceTickets, o => o.MapFrom(s => s.SourceTickets));

            CreateMap<WorkOrderEntity, WorkOrderListDto>()
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.PriorityName, o => o.MapFrom(s => labels.GetTitle(s.Priority)))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.SupervisorName, o => o.MapFrom(s => s.Supervisor != null ? s.Supervisor.UserName : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null));

            CreateMap<WorkOrderCreateDto, WorkOrderEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.WorkOrderNumber, o => o.Ignore()) // توسط سرویس تولید می‌شود
                .ForMember(d => d.Status, o => o.MapFrom(_ => WorkOrderStatus.Planned))
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Supervisor, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.WorkflowInstance, o => o.Ignore())
                .ForMember(d => d.SourceTickets, o => o.Ignore())
                .ForMember(d => d.Tasks, o => o.Ignore())
                .ForMember(d => d.PartUsages, o => o.Ignore())
                .ForMember(d => d.PersonnelUsages, o => o.Ignore())
                .ForMember(d => d.StockDocuments, o => o.Ignore())
                .ForMember(d => d.HSEClearances, o => o.Ignore())
                .ForMember(d => d.Loans, o => o.Ignore());

            CreateMap<WorkOrderUpdateDto, WorkOrderEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.WorkOrderNumber, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnitId, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Supervisor, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.WorkflowInstance, o => o.Ignore())
                .ForMember(d => d.SourceTickets, o => o.Ignore())
                .ForMember(d => d.Tasks, o => o.Ignore())
                .ForMember(d => d.PartUsages, o => o.Ignore())
                .ForMember(d => d.PersonnelUsages, o => o.Ignore())
                .ForMember(d => d.StockDocuments, o => o.Ignore())
                .ForMember(d => d.HSEClearances, o => o.Ignore())
                .ForMember(d => d.Loans, o => o.Ignore());

            // =========================================================
            //  WorkOrderTask
            // =========================================================

            CreateMap<WorkOrderTaskEntity, WorkOrderTaskDto>()
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.AssignedToName, o => o.MapFrom(s => s.AssignedTo != null ? s.AssignedTo.UserName : null))
                .ForMember(d => d.MaintenanceActivityTitle, o => o.MapFrom(s =>
                    s.MaintenanceActivity != null ? s.MaintenanceActivity.Title : null));

            CreateMap<WorkOrderTaskCreateDto, WorkOrderTaskEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Status, o => o.MapFrom(_ => WorkOrderTaskStatus.Pending))
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.AssignedTo, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityResult, o => o.Ignore())
                .ForMember(d => d.StockDocuments, o => o.Ignore());

            // =========================================================
            //  MaintenanceActivity
            // =========================================================

            CreateMap<MaintenanceActivityEntity, MaintenanceActivityDto>()
                .ForMember(d => d.TypeName, o => o.MapFrom(s =>
                    s.Type.HasValue ? labels.GetTitle(s.Type.Value) : null))
                .ForMember(d => d.RequiredSkillLevelName, o => o.MapFrom(s =>
                    s.RequiredSkillLevel.HasValue ? labels.GetTitle(s.RequiredSkillLevel.Value) : null))
                .ForMember(d => d.ExecutionLevelName, o => o.MapFrom(s =>
                    s.ExecutionLevel.HasValue ? labels.GetTitle(s.ExecutionLevel.Value) : null))
                .ForMember(d => d.CriticalityName, o => o.MapFrom(s =>
                    s.Criticality.HasValue ? labels.GetTitle(s.Criticality.Value) : null))
                .ForMember(d => d.TriggerTypeName, o => o.MapFrom(s =>
                    s.TriggerType.HasValue ? labels.GetTitle(s.TriggerType.Value) : null));

            CreateMap<MaintenanceActivityEntity, MaintenanceActivityListDto>()
                .ForMember(d => d.TypeName, o => o.MapFrom(s =>
                    s.Type.HasValue ? labels.GetTitle(s.Type.Value) : null))
                .ForMember(d => d.CriticalityName, o => o.MapFrom(s =>
                    s.Criticality.HasValue ? labels.GetTitle(s.Criticality.Value) : null));

            CreateMap<MaintenanceActivityCreateDto, MaintenanceActivityEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.SourceActivity, o => o.Ignore())
                .ForMember(d => d.InheritedActivities, o => o.Ignore())
                .ForMember(d => d.Assignments, o => o.Ignore())
                .ForMember(d => d.Requirements, o => o.Ignore())
                .ForMember(d => d.Results, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore());

            // =========================================================
            //  MaintenanceActivityResult
            // =========================================================

            CreateMap<MaintenanceActivityResultEntity, MaintenanceActivityResultDto>()
                .ForMember(d => d.MaintenanceActivityTitle, o => o.MapFrom(s =>
                    s.MaintenanceActivity != null ? s.MaintenanceActivity.Title : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.PreviousStatusName, o => o.MapFrom(s =>
                    s.PreviousStatusValue.HasValue ? labels.GetTitle(s.PreviousStatusValue.Value) : null))
                .ForMember(d => d.NewStatusName, o => o.MapFrom(s =>
                    s.NewStatusValue.HasValue ? labels.GetTitle(s.NewStatusValue.Value) : null))
                .ForMember(d => d.SourceTypeName, o => o.MapFrom(s => labels.GetTitle(s.SourceType)))
                .ForMember(d => d.ResultStatusName, o => o.MapFrom(s => labels.GetTitle(s.ResultStatus)))
                .ForMember(d => d.PerformedByName, o => o.MapFrom(s => s.PerformedBy != null ? s.PerformedBy.UserName : null))
                .ForMember(d => d.VerifiedByName, o => o.MapFrom(s => s.VerifiedBy != null ? s.VerifiedBy.UserName : null));

            CreateMap<MaintenanceActivityResultCreateDto, MaintenanceActivityResultEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.NewStatusValue, o => o.MapFrom(s => s.NewAssetStatus))
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.AssetStatusHistory, o => o.Ignore())
                .ForMember(d => d.PerformedBy, o => o.Ignore())
                .ForMember(d => d.VerifiedBy, o => o.Ignore())
                .ForMember(d => d.PartUsages, o => o.Ignore())
                .ForMember(d => d.PersonnelUsages, o => o.Ignore())
                .ForMember(d => d.ChecklistResults, o => o.Ignore());

            // =========================================================
            //  PartUsage & PersonnelUsage
            // =========================================================

            CreateMap<MaintenancePartUsageEntity, MaintenancePartUsageDto>()
                .ForMember(d => d.CatalogCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.SerialNumber, o => o.MapFrom(s => s.SerialAsset != null ? s.SerialAsset.SerialNumber : null))
                .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name: null)); 

            CreateMap<MaintenancePartUsageCreateDto, MaintenancePartUsageEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityResult, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.SerialAsset, o => o.Ignore());

            CreateMap<MaintenancePersonnelUsageEntity, MaintenancePersonnelUsageDto>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.UserName : null))
                .ForMember(d => d.RoleName, o => o.MapFrom(s => s.Role != null ? s.Role.Name : null));

            CreateMap<MaintenancePersonnelUsageCreateDto, MaintenancePersonnelUsageEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivityResult, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Role, o => o.Ignore());




            CreateMap<MaintenanceChecklistResultEntity, MaintenanceChecklistResultDto>()
                .ForMember(d => d.ChecklistText, o => o.MapFrom(s => s.MaintenanceChecklist != null ? s.MaintenanceChecklist.Text : null));

            CreateMap<MaintenanceActivityAssignmentEntity, MaintenanceActivityAssignmentDto>()
                .ForMember(d => d.MaintenanceActivityTitle, o => o.MapFrom(s => s.MaintenanceActivity.Title))
                .ForMember(d => d.CatalogCategoryName, o => o.MapFrom(s => s.CatalogCategory != null ? s.CatalogCategory.Name : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null));

            CreateMap<MaintenanceActivityAssignmentDto, MaintenanceActivityAssignmentEntity>()
                .ForMember(d => d.MaintenanceActivityId, o => o.Ignore())
                .ForMember(d => d.MaintenanceActivity, o => o.Ignore())
                .ForMember(d => d.CatalogCategory, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.EventType, o => o.Ignore());

            CreateMap<MaintenanceActivityDto, MaintenanceActivityEntity>()
                .ForMember(d => d.Assignments, o => o.Ignore())
                .ForMember(d => d.SourceActivity, o => o.Ignore())
                .ForMember(d => d.InheritedActivities, o => o.Ignore())
                .ForMember(d => d.Requirements, o => o.Ignore())
                .ForMember(d => d.Results, o => o.Ignore())
                .ForMember(d => d.ChecklistAssignments, o => o.Ignore());

            CreateMap<MaintenanceEventTypeEntity, MaintenanceEventTypeDto>().ReverseMap();
            // پراپرتی زائد Assignments را از MaintenanceEventTypeDto حذف کن

        }
    }
}