using Application.DTOs.Auth;
using AutoMapper;
using Core.Entities;

namespace Application.Mappings
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<UserEntity, UserDto>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.UserName ?? string.Empty))
                .ForMember(d => d.Email, o => o.MapFrom(s =>
                    s.People != null ? (s.People.Email ?? s.Email ?? string.Empty) : (s.Email ?? string.Empty)))
                .ForMember(d => d.FirstName, o => o.MapFrom(s => s.People != null ? s.People.Name : string.Empty))
                .ForMember(d => d.LastName, o => o.MapFrom(s => s.People != null ? s.People.LastName : string.Empty))
                .ForMember(d => d.Roles, o => o.Ignore())
                .ForMember(d => d.Permissions, o => o.Ignore())
                .ForMember(d => d.LastLogin, o => o.MapFrom(s => s.LastLogin));
        }
    }
}