using Application.DTOs.HSE;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Enums;

namespace Application.Mappings
{
    public class HSEProfile : Profile
    {
        public HSEProfile(IEnumLabelProvider labels)
        {
            // HSERecord — Status still FK to SystemEnum (int), no enum name needed
            CreateMap<HSERecordEntity, HSERecordDto>()
                .ForMember(d => d.StatusName, o => o.Ignore());

            CreateMap<HSERecordDto, HSERecordEntity>()
                .ForMember(d => d.People, o => o.Ignore())
                .ForMember(d => d.SafetyOfficer, o => o.Ignore())
                .ForMember(d => d.ApprovedByManager, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore());

            // HSEClearance — ClearanceType/Status are enums
            //CreateMap<HSEClearanceEntity, HSEClearanceDto>()
            //    .ForMember(d => d.ClearanceTypeName, o => o.MapFrom(s => labels.GetTitle(s.ClearanceType)))
            //    .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)));
        }
    }
}