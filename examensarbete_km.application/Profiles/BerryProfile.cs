using AutoMapper;
using examensarbete_km.domain.Entities;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Profiles;

public class BerryProfile : Profile
{
    public BerryProfile()
    {
        CreateMap<BerryType, BerryTypeDto>();
        CreateMap<BerryLocationToCreateDto, BerryLocation>();
        CreateMap<BerryLocation, BerryLocationDto>();
        CreateMap<BerryLocation, BerryGeoJsonDto>();
        CreateMap<BerryLocationDto, BerryLocation>();
        CreateMap<BerryLocation, BerryLocationDto>();
    }
}
