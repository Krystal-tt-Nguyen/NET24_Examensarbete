using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Validators;

public class BerryValidator(IBerryRepository berryRepository) : IBerryValidator
{
    private async Task<bool> DoesBerryLocationExist(int berryLocationId)
    {
        var berryLocation = await berryRepository.GetBerryLocationByIdAsync(berryLocationId);

        return berryLocation != null;
    }
    public async Task<ValidateResult> ValidateBerryLocationToDelete(int berryLocationId)
    {
        if (await DoesBerryLocationExist(berryLocationId))
        {
            return ValidateResult.IsValid();
        }

        return ValidateResult.IsNotValid("Bärstället finns inte.");
    }
}
