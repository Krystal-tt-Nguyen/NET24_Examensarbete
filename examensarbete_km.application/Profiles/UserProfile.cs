using AutoMapper;
using examensarbete_km.domain.Entities;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<UserDto, User>();
        CreateMap<User, UserDto>();
        CreateMap<UserToCreateDto, User>();
        CreateMap<User, UserToCreateDto>();
    }
}
