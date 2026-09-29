using AutoMapper;

using Application.DTOs.OperationReport;

using Core.Entities.OperationReport;

namespace Application.Mappings
{
    public class OperationReportProfile : Profile
    {
        public OperationReportProfile()
        {
            CreateMap<OperationReportEntity, OperationReportDto>()
                .ForMember(d => d.ReportTypeName, o => o.MapFrom(s => s.ReportType != null ? s.ReportType.Title : null))
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null))
                .ForMember(d => d.ShiftName, o => o.MapFrom(s => s.Shift != null ? s.Shift.Title : null))
                .ForMember(d => d.ShiftTypeName, o => o.MapFrom(s => s.ShiftType != null ? s.ShiftType.Title : null))
                .ForMember(d => d.ShiftEngineerName, o => o.MapFrom(s => s.ShiftEngineer != null ? s.ShiftEngineer.UserName : null))
                .ForMember(d => d.ApprovedByName, o => o.MapFrom(s => s.ApprovedBy != null ? s.ApprovedBy.UserName : null));

            CreateMap<OperationReportItemEntity, OperationReportItemDto>()
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null));

            CreateMap<CreateOperationReportDto, OperationReportEntity>()
                .ForMember(d => d.ReportItems, o => o.Ignore())
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore());

            CreateMap<CreateOperationReportItemDto, OperationReportItemEntity>()
                .ForMember(d => d.AttributeValues, o => o.Ignore())
                .ForMember(d => d.ActivityResults, o => o.Ignore())
                .ForMember(d => d.AssetStatuses, o => o.Ignore());
        }
    }
}
