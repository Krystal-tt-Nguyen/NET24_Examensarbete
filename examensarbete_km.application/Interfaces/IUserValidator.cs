using examensarbete_km.application.Helpers;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Interfaces;

public interface IUserValidator
{
    ValidateResult DoesEmailExist(string email);
    ValidateResult DoesUsernameExist(string username);
    //ValidateResult ValidateUserToRegister(UserToCreateDto userToCreate);
}
