using AutoMapper;

using Application.DTOs.ActivityReport;

using Core.Entities.ActivityReport;

namespace Application.Mappings
{
    public class ActivityReportAttributeValueProfile : Profile
    {
        public ActivityReportAttributeValueProfile()
        {
            CreateMap<ActivityReportAttributeValueEntity, ActivityReportAttributeValueDto>()
                .ForMember(d => d.AttributeKey, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.AttributeKey : null))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.Title : null));

            CreateMap<CreateActivityReportAttributeValueDto, ActivityReportAttributeValueEntity>();
        }
    }
}
