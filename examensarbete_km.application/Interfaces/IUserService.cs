using examensarbete_km.application.Helpers;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Interfaces;

public interface IUserService
{
    Task<ServiceResult<UserDto>> LoginAsync(LoginDto loginRequest);
    ServiceResult<UserDto> RegisterNewUser(UserToCreateDto userToCreate);
}
