using AutoMapper;
using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Services;

public class UserService(IMapper mapper, IUserRepository userRepository) : IUserService
{
    public async Task<ServiceResult<UserDto>> LoginAsync(LoginDto loginRequest)
    {
        var user = await userRepository.GetUserByEmailAsync(loginRequest.Email);

        if (user is null)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.NotFound, "Ingen användare hittades.");
        }

        // Använda vanlig password tills Hash-funktionen är på plats
        if (user.PasswordHash != loginRequest.Password)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.Forbidden, "Fel lösenord.");
        }

        return ServiceResult<UserDto>.Ok(mapper.Map<UserDto>(user));
    }
}
