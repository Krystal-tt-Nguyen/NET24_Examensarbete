using examensarbete_km.application.Interfaces;
using examensarbete_km.domain.Entities;
using examensarbete_km.shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace examensarbete_km.infrastructure.Repositories;

public class BerryRepository(BerryContext context) : IBerryRepository
{
    public async Task<BerryLocation> AddNewBerryLocationAsync(BerryLocation berryLocation)
    {
        await context.BerryLocations.AddAsync(berryLocation);
        await context.SaveChangesAsync();

        return berryLocation;
    }

    public async Task<IEnumerable<BerryType?>> GetBerryTypesAsync()
    {
        return await context.BerryTypes.AsNoTracking().ToListAsync();
    }
}
