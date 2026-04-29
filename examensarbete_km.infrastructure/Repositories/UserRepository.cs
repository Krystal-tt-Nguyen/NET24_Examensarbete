using examensarbete_km.application.Interfaces;
using examensarbete_km.domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace examensarbete_km.infrastructure.Repositories;

public class UserRepository(BerryContext context) : IUserRepository
{
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await context.Users.FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        return await context.Users.Where(u => u.Username == username).FirstOrDefaultAsync();
    }

    public async Task<User> RegisterNewUserAsync(User user)
    {
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        return user;
    }

    public async Task<User?> GetUserByIdAsync(int userId)
    {
        return await context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .FirstOrDefaultAsync();
    }
}
