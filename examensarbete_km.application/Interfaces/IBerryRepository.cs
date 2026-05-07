using examensarbete_km.domain.Entities;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Interfaces;

public interface IBerryRepository
{
    Task<IEnumerable<BerryType?>> GetBerryTypesAsync();
    Task<BerryLocation> AddNewBerryLocationAsync(BerryLocation berryLocation);
    Task<IEnumerable<BerryLocation>> GetBerryLocationsByUserIdAsync(int userId);
    BerryLocation DeleteBerryLocation(BerryLocation berryLocation);
    Task<BerryLocation?> GetBerryLocationByIdAsync(int berryLocationId);
    Task<BerryLocation> UpdateBerryLocationAsync(BerryLocation berryLocation);
}

