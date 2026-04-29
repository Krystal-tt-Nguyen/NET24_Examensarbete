using examensarbete_km.domain.Entities;

namespace examensarbete_km.application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserByEmailAsync(string email); 
    Task<User> RegisterNewUserAsync(User user);
    Task<User?> GetUserByUsernameAsync(string username);
    Task<User?> GetUserByIdAsync(int userId);
}
