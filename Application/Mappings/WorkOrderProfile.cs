using Application.DTOs.WorkOrder;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Enums;

namespace Application.Mappings
{
    public class WorkOrderProfile : Profile
    {
        public WorkOrderProfile(IEnumLabelProvider labels)
        {
            CreateMap<WorkOrderEntity, WorkOrderDto>()
                .ForMember(d => d.TaskCount, o => o.MapFrom(s => s.Tasks.Count(t => !t.IsDeleted)))
                .ForMember(d => d.WorkOrderReasonName, o => o.MapFrom(s => labels.GetTitle(s.WorkOrderReason)))
                .ForMember(d => d.MaintenanceTypeName, o => o.MapFrom(s =>
                    s.MaintenanceType.HasValue ? labels.GetTitle(s.MaintenanceType.Value) : null))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.PriorityName, o => o.MapFrom(s => labels.GetTitle(s.Priority)))
                .ForMember(d => d.ConditionBeforeName, o => o.MapFrom(s =>
                    s.ConditionBefore.HasValue ? labels.GetTitle(s.ConditionBefore.Value) : null))
                .ForMember(d => d.ConditionAfterName, o => o.MapFrom(s =>
                    s.ConditionAfter.HasValue ? labels.GetTitle(s.ConditionAfter.Value) : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.PartUsages, o => o.MapFrom(s => s.PartUsages))
                .ForMember(d => d.PersonnelUsages, o => o.MapFrom(s => s.PersonnelUsages));
        }
    }
}