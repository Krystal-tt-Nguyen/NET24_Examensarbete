using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Validators;

public class UserValidator(IUserRepository userRepository) : IUserValidator
{
    
    private async Task<bool> DoesEmailExistAsync(string email)
    {
        var user = await userRepository.GetUserByEmailAsync(email);

        return user != null;
    }

    private async Task<bool> DoesUsernameExistAsync(string username)
    {
        var user = await userRepository.GetUserByUsernameAsync(username);

        return user != null;
    }

    private async Task<bool> DoesUserIdExistAsync(int userId)
    {
        var user = await userRepository.GetUserByIdAsync(userId);

        return user != null;
    }

    public async Task<ValidateResult> ValidateUserToRegisterAsync(UserToCreateDto userToCreate)
    {
        if (await DoesEmailExistAsync(userToCreate.Email))
        {
            return ValidateResult.IsNotValid($"Användare med email {userToCreate.Email} finns redan.");
        }

        if (await DoesUsernameExistAsync(userToCreate.Username))
        {
            return ValidateResult.IsNotValid($"Användare med användarnamn {userToCreate.Username} finns redan.");
        }

        return ValidateResult.IsValid();

    }

    public async Task<ValidateResult> ValidateBerryLocationsForUser(int userId)
    {
        if (await DoesUserIdExistAsync(userId))
        {
            return ValidateResult.IsValid();
        }

        return ValidateResult.IsNotValid($"Användare finns inte.");
    }
}
