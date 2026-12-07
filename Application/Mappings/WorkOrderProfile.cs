using Application.DTOs.WorkOrder;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Entities.WorkOrder;
using Core.Enums;

namespace Application.Mappings
{
    public class WorkOrderProfile : Profile
    {
        public WorkOrderProfile(IEnumLabelProvider labels)
        {
            // WorkOrder
            CreateMap<WorkOrderEntity, WorkOrderDto>()
                .ForMember(d => d.TaskCount, o => o.MapFrom(s => s.Tasks.Count(t => !t.IsDeleted)))
                .ForMember(d => d.WorkOrderReasonName, o => o.MapFrom(s => labels.GetTitle(s.WorkOrderReason)))
                .ForMember(d => d.MaintenanceTypeName, o => o.MapFrom(s =>
                    s.MaintenanceType.HasValue ? labels.GetTitle(s.MaintenanceType.Value) : null))
                .ForMember(d => d.PriorityName, o => o.MapFrom(s => labels.GetTitle(s.Priority)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.SupervisorName, o => o.MapFrom(s => s.Supervisor != null ? s.Supervisor.UserName : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.PartUsages, o => o.MapFrom(s => s.PartUsages))
                .ForMember(d => d.PersonnelUsages, o => o.MapFrom(s => s.PersonnelUsages));

            CreateMap<WorkOrderEntity, WorkOrderListDto>()
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.PriorityName, o => o.MapFrom(s => labels.GetTitle(s.Priority)))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.SupervisorName, o => o.MapFrom(s => s.Supervisor != null ? s.Supervisor.UserName : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null));

            // Ticket (moved/completed here)
            CreateMap<TicketEntity, TicketDto>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => labels.GetTitle(s.Category)))
                .ForMember(d => d.PriorityName, o => o.MapFrom(s => labels.GetTitle(s.Priority)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.AssignedToName, o => o.MapFrom(s => s.AssignedTo != null ? s.AssignedTo.UserName : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.CatalogTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.OwnerOrgUnitName, o => o.MapFrom(s => s.OwnerOrgUnit != null ? s.OwnerOrgUnit.Name : null))
                .ForMember(d => d.WorkOrderNumber, o => o.MapFrom(s => s.WorkOrder != null ? s.WorkOrder.WorkOrderNumber : null));

            CreateMap<TicketCreateDto, TicketEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnitId, o => o.Ignore())
                .ForMember(d => d.AssignedTo, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.WorkflowInstance, o => o.Ignore())
                .ForMember(d => d.Comments, o => o.Ignore())
                .ForMember(d => d.Attachments, o => o.Ignore());

            CreateMap<TicketUpdateDto, TicketEntity>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnitId, o => o.Ignore())
                .ForMember(d => d.AssignedTo, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.WorkOrder, o => o.Ignore())
                .ForMember(d => d.OwnerOrgUnit, o => o.Ignore())
                .ForMember(d => d.WorkflowInstance, o => o.Ignore())
                .ForMember(d => d.Comments, o => o.Ignore())
                .ForMember(d => d.Attachments, o => o.Ignore());
        }
    }
}
