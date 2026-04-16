using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Validators;

public class UserValidator : IUserValidator
{
    private readonly IUserRepository _userRepository;

    public UserValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }
    public ValidateResult DoesEmailExist(string email)
    {
        var user = _userRepository.GetUserByEmail(email);

        if (user == null)
        {
            return ValidateResult.IsValid();
        }

        return ValidateResult.IsNotValid($"Användare med email {email} finns redan.");
    }

    public ValidateResult DoesUsernameExist(string username)
    {
        var user = _userRepository.GetUserByUsername(username);

        if (user == null)
        {
            return ValidateResult.IsValid();
        }

        return ValidateResult.IsNotValid($"Användare med användarnamn {username} finns redan.");
    }

    //public ValidateResult ValidateUserToRegister(UserToCreateDto userToCreate)
    //{
        
    //}
}
