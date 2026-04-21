using examensarbete_km.application.Interfaces;
using examensarbete_km.domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace examensarbete_km.infrastructure.Repositories;

public class BerryRepository(BerryContext context) : IBerryRepository
{
    public async Task<IEnumerable<BerryType?>> GetBerryTypesAsync()
    {
        return await context.BerryTypes.AsNoTracking().ToListAsync();
    }
}
