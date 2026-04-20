using examensarbete_km.domain.Entities;

namespace examensarbete_km.application.Interfaces;

public interface IBerryRepository
{
    Task<IEnumerable<BerryType?>> GetBerryTypesAsync();
}

