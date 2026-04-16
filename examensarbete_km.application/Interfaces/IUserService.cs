using examensarbete_km.application.Helpers;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Interfaces;

public interface IUserService
{
    ServiceResult<UserDto> RegisterNewUser(UserToCreateDto userToCreate);
}
