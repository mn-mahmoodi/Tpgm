using AutoMapper;

using Application.DTOs.OperationReport;

using Core.Entities.OperationReport;

namespace Application.Mappings
{
    public class OperationReportTypeProfile : Profile
    {
        public OperationReportTypeProfile()
        {
            CreateMap<OperationReportTypeEntity, OperationReportTypeDto>()
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Title : null))
                .ForMember(d => d.PermissionName, o => o.MapFrom(s => s.Permission != null ? s.Permission.Name : null));

            CreateMap<CreateOperationReportTypeDto, OperationReportTypeEntity>()
                .ForMember(d => d.Reports, o => o.Ignore())
                .ForMember(d => d.AttributeAssignments, o => o.Ignore());
        }
    }
}
