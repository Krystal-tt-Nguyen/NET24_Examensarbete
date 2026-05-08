using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Interfaces;

public interface ITokenService
{
    string CreateToken(UserDto user);
}
