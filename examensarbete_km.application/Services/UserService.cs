using AutoMapper;
using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.domain.Entities;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Services;

public class UserService(IMapper mapper, IUserRepository userRepository, IUserValidator userValidator) : IUserService
{
    public async Task<ServiceResult<UserDto>> LoginAsync(LoginDto loginRequest)
    {
        var user = await userRepository.GetUserByEmailAsync(loginRequest.Email);

        if (user is null || user.PasswordHash != loginRequest.Password)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.Unauthorized, "Fel e-postadress eller lösenord.");
        }

        return ServiceResult<UserDto>.Ok(mapper.Map<UserDto>(user));
    }
    public async Task<ServiceResult<UserDto>> RegisterNewUserAsync(UserToCreateDto userToCreate)
    {
        var isUserValid = await userValidator.ValidateUserToRegisterAsync(userToCreate);

        if (!isUserValid.Valid)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.Conflict, isUserValid.ErrorMessage);
        }

        var userEntity = mapper.Map<User>(userToCreate);

        var createdUser = await userRepository.RegisterNewUserAsync(userEntity);

        return ServiceResult<UserDto>.Ok(mapper.Map<UserDto>(createdUser));
    }
}
