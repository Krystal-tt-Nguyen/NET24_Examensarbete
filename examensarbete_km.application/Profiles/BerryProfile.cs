using AutoMapper;
using examensarbete_km.domain.Entities;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Profiles;

public class BerryProfile : Profile
{
    public BerryProfile()
    {
        CreateMap<BerryType, BerryTypeDto>();
    }
}
