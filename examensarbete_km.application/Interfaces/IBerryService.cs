using examensarbete_km.application.Helpers;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Interfaces;

public interface IBerryService
{
    Task<ServiceResult<IEnumerable<BerryTypeDto>>> GetBerryTypesAsync();
    ServiceResult<IEnumerable<BerryQuantityDto>> GetBerryQuantityTypes();
    Task<ServiceResult<BerryLocationDto>> AddNewBerryLocationAsync(BerryLocationToCreateDto berryLocationToCreateDto);
    Task<ServiceResult<IEnumerable<BerryLocationDto>>> GetBerryLocationsByUserIdAsync(int userId);
    Task<ServiceResult<IEnumerable<BerryGeoJsonDto>>> GetBerryLocationsGeoJsonByUserIdAsync(int userId);
    Task<ServiceResult<bool>> DeleteBerryLocationAsync(int berryLocationId, int userId);
    Task<ServiceResult<BerryLocationDto>> UpdateBerryLocationAsync(int userId, BerryLocationDto berryLocationToUpdate);
}
