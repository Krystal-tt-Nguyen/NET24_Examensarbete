using AutoMapper;
using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Services;

public class BerryService(IBerryRepository berryRepository, IMapper mapper) : IBerryService
{
    public async Task<ServiceResult<IEnumerable<BerryTypeDto>>> GetBerryTypesAsync()
    {
        var berryTypeList = await berryRepository.GetBerryTypesAsync();

        if (berryTypeList is null)
        {
            return ServiceResult<IEnumerable<BerryTypeDto>>.Fail(ServiceError.NotFound, "Inga bärtyper hittades");
        }

        var berryTypesListDto = mapper.Map<IEnumerable<BerryTypeDto>>(berryTypeList);

        return ServiceResult<IEnumerable<BerryTypeDto>>.Ok(berryTypesListDto);
    }
}
