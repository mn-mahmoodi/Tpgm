using AutoMapper;

using Application.DTOs.Asset;
using Core.Entities.Asset;
using Core.Entities;

namespace Application.Mappings
{
    public class AssetStatusProfile : Profile
    {
        public AssetStatusProfile()
        {
            CreateMap<AssetStatusHistoryEntity, AssetStatusDto>()
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.AssetTitle, o => o.MapFrom(s => s.Asset != null ? s.Asset.Title : null))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => s.Status != null ? s.Status.Title : null))
                .ForMember(d => d.PreviousStatusName, o => o.MapFrom(s => s.PreviousStatus != null ? s.PreviousStatus.Title : null))
                .ForMember(d => d.ChangeSourceTypeName, o => o.MapFrom(s => s.ChangeSourceType != null ? s.ChangeSourceType.Title : null))
                .ForMember(d => d.ChangedByName, o => o.MapFrom(s => s.ChangedBy != null ? s.ChangedBy.UserName : null));

            CreateMap<CreateAssetStatusDto, AssetStatusHistoryEntity>()
                .ForMember(d => d.PreviousStatusId, o => o.Ignore())
                .ForMember(d => d.ChangedAt, o => o.Ignore());
        }
    }
}
