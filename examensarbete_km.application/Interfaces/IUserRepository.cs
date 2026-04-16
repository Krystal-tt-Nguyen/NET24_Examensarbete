using examensarbete_km.domain.Entities;

namespace examensarbete_km.application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserByEmailAsync(string email); 
    Task RegisterNewUser(User user);
    Task<User?> GetUserByEmail(string email);
    Task<User?> GetUserByUsername(string username);
}
