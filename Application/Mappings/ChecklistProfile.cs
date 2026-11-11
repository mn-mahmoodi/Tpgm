using Application.DTOs.Checklist;
using AutoMapper;
using Core.Entities;

namespace Application.Mappings
{
    public class ChecklistProfile : Profile
    {
        public ChecklistProfile()
        {
            // Direct entity → dto (main checklist library)
            CreateMap<MaintenanceChecklistEntity, ChecklistDto>().ReverseMap();

            // Assignment entity → dto (used when nested under an attribute / owner)
            CreateMap<MaintenanceChecklistAssignmentEntity, ChecklistDto>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.MaintenanceChecklistId))
                .ForMember(d => d.Text, o => o.MapFrom(s => s.MaintenanceChecklist != null ? s.MaintenanceChecklist.Text : string.Empty))
                .ForMember(d => d.InputTypeId, o => o.MapFrom(s => s.MaintenanceChecklist != null ? s.MaintenanceChecklist.InputTypeId : 0))
                .ForMember(d => d.Unit, o => o.MapFrom(s => s.MaintenanceChecklist != null ? s.MaintenanceChecklist.Unit : null))
                .ForMember(d => d.MinValue, o => o.MapFrom(s => s.MaintenanceChecklist != null ? s.MaintenanceChecklist.MinValue : null))
                .ForMember(d => d.MaxValue, o => o.MapFrom(s => s.MaintenanceChecklist != null ? s.MaintenanceChecklist.MaxValue : null))
                .ForMember(d => d.IsRequired, o => o.MapFrom(s => s.MaintenanceChecklist != null && s.MaintenanceChecklist.IsRequired))
                .ForMember(d => d.SortOrder, o => o.MapFrom(s => s.SortOrder))
                .ForMember(d => d.CreateDate, o => o.MapFrom(s => s.CreateDate))
                .ForMember(d => d.CreatedBy, o => o.MapFrom(s => s.CreatedBy));

            // Checklist result → dto
            CreateMap<MaintenanceChecklistResultEntity, ChecklistResultDto>()
                .ForMember(d => d.MaintenanceChecklistItemId, o => o.MapFrom(s => s.MaintenanceChecklistId));
        }
    }
}