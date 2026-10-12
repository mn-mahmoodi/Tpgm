using AutoMapper;

using Application.DTOs.ActivityReport;

using Core.Entities.ActivityReport;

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
}
