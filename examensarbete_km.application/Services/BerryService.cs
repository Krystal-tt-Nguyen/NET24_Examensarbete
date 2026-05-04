using AutoMapper;
using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.domain.Entities;
using examensarbete_km.domain.Enums;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Services;

public class BerryService(IBerryRepository berryRepository, IMapper mapper,
    IUserValidator userValidator, IBerryValidator berryValidator) : IBerryService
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

    public ServiceResult<IEnumerable<BerryQuantityDto>> GetBerryQuantityTypes()
    {
        var berryEnums = Enum.GetValues<BerryQuantity>()
            .Select(value => new BerryQuantityDto
            {
                Id = (int)value,
                Name = value switch
                {
                    BerryQuantity.Few => "Få",
                    BerryQuantity.Some => "Några",
                    BerryQuantity.Many => "Många",
                    BerryQuantity.Massive => "Massor",
                    _ => "Okänt"
                }
            });

        return ServiceResult<IEnumerable<BerryQuantityDto>>.Ok(berryEnums);
    }

    public async Task<ServiceResult<BerryLocationDto>> AddNewBerryLocationAsync(BerryLocationToCreateDto berryLocationToCreateDto)
    {
        var berryLocationEntity = mapper.Map<BerryLocation>(berryLocationToCreateDto);

        var createdBerryLocation = await berryRepository.AddNewBerryLocationAsync(berryLocationEntity);

        return ServiceResult<BerryLocationDto>.Ok(mapper.Map<BerryLocationDto>(createdBerryLocation));
    }

    public async Task<ServiceResult<IEnumerable<BerryGeoJsonDto>>> GetBerryLocationsGeoJsonByUserIdAsync(int userId)
    {
        var berryLocations = await berryRepository.GetBerryLocationsByUserIdAsync(userId);        
        
        var geojson = mapper.Map<IEnumerable<BerryGeoJsonDto>>(berryLocations);
        
        return ServiceResult<IEnumerable<BerryGeoJsonDto>>.Ok(geojson);
    }

    public async Task<ServiceResult<IEnumerable<BerryLocationDto>>> GetBerryLocationsByUserIdAsync(int userId)
    {
        var isUserValid = await userValidator.ValidateBerryLocationsForUser(userId);

        if (!isUserValid.Valid)
        {
            return ServiceResult<IEnumerable<BerryLocationDto>>.Fail(ServiceError.NotFound,
                isUserValid.ErrorMessage);
        }

        var berryLocations = await berryRepository.GetBerryLocationsByUserIdAsync(userId);

        if (!berryLocations.Any())
        {
            return ServiceResult<IEnumerable<BerryLocationDto>>.Fail(ServiceError.NotFound, "Inga bärfynd finns.");
        }

        var berryLocationsDto = mapper.Map<IEnumerable<BerryLocationDto>>(berryLocations);

        return ServiceResult<IEnumerable<BerryLocationDto>>.Ok(berryLocationsDto);
    }

    public async Task<ServiceResult<bool>> DeleteBerryLocationAsync(int berryLocationId, int userId)
    {
        var validBerryLocation = await berryValidator.ValidateBerryLocation(berryLocationId);
        if (!validBerryLocation.Valid)
        {
            return ServiceResult<bool>.Fail(ServiceError.NotFound, validBerryLocation.ErrorMessage);
        }

        var berryLocation = await berryRepository.GetBerryLocationByIdAsync(berryLocationId);

        if (berryLocation!.UserId != userId)
        {
            return ServiceResult<bool>.Fail(ServiceError.Unauthorized, $"Du äger inte " +
                $"detta bärställe.");
        }

        berryLocation = berryRepository.DeleteBerryLocation(berryLocation!);

        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<BerryLocationDto>> UpdateBerryLocationAsync(int userId, BerryLocationDto berryLocationToUpdate)
    {
        var validBerryLocation = await berryValidator.ValidateBerryLocation(berryLocationToUpdate.Id);
        if (!validBerryLocation.Valid)
        {
            return ServiceResult<BerryLocationDto>.Fail(ServiceError.NotFound, validBerryLocation.ErrorMessage);
        }

        var berryLocation = await berryRepository.GetBerryLocationByIdAsync(berryLocationToUpdate.Id);

        if (berryLocation!.UserId != userId)
        {
            return ServiceResult<BerryLocationDto>.Fail(ServiceError.Unauthorized, $"Du äger inte " +
                $"detta bärställe.");
        }

        var berryLocationToUpdateEntity = mapper.Map<BerryLocation>(berryLocationToUpdate);

        var updatedBerryLocation = await berryRepository.UpdateBerryLocationAsync(berryLocationToUpdateEntity);

        var updatedBerryLocationDto = mapper.Map<BerryLocationDto>(updatedBerryLocation);

        return ServiceResult<BerryLocationDto>.Ok(updatedBerryLocationDto);
    }
}
