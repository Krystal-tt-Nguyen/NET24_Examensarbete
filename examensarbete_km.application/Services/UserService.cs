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

        if (user is null || user.PasswordHash != loginRequest.Password)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.Unauthorized, "Fel e-postadress eller lösenord.");
        }        

        return ServiceResult<UserDto>.Ok(mapper.Map<UserDto>(user));
    }
}
