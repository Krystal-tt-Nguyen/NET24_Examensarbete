using examensarbete_km.application.Helpers;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Interfaces;

public interface IUserValidator
{
    Task<ValidateResult> ValidateUserToRegisterAsync(UserToCreateDto userToCreate);
    Task<ValidateResult> ValidateBerryLocationsForUser(int userId);
}
