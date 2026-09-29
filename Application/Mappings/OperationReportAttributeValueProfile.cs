using AutoMapper;

using Application.DTOs.OperationReport;

using Core.Entities.OperationReport;

namespace Application.Mappings
{
    public class OperationReportAttributeValueProfile : Profile
    {
        public OperationReportAttributeValueProfile()
        {
            CreateMap<OperationReportAttributeValueEntity, OperationReportAttributeValueDto>()
                .ForMember(d => d.AttributeKey, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.AttributeKey : null))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Attribute != null ? s.Attribute.Title : null));

            CreateMap<CreateOperationReportAttributeValueDto, OperationReportAttributeValueEntity>();
        }
    }
}
