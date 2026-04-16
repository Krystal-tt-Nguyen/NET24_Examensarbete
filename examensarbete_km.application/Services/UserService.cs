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
    public ServiceResult<UserDto> RegisterNewUser(UserToCreateDto userToCreate)
    {
        var emailResult = _userValidator.DoesEmailExist(userToCreate.Email);

        if (!emailResult.Valid)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.Conflict, emailResult.ErrorMessage);
        }

        var usernameResult = _userValidator.DoesUsernameExist(userToCreate.Username);

        if (!usernameResult.Valid)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.Conflict, usernameResult.ErrorMessage);
        }

        var userEntity = _mapper.Map<User>(userToCreate);

        var createdUser = _userRepository.RegisterNewUser(userEntity);

        return ServiceResult<UserDto>.Ok(_mapper.Map<UserDto>(createdUser));

    }
}
