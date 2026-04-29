using examensarbete_km.application.Helpers;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Interfaces;

public interface IBerryValidator
{
    Task<ValidateResult> ValidateBerryLocationToDelete(int berryLocationId);
}
