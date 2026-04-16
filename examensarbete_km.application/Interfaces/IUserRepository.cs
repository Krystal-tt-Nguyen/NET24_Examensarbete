using examensarbete_km.domain.Entities;

namespace examensarbete_km.application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserByEmailAsync(string email); 
}
