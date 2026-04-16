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

    public async Task<User?> GetUserByEmail(string email)
    {
        return await _context.Users.Where(u => u.Email == email).FirstOrDefaultAsync();
    }

    public async Task<User?> GetUserByUsername(string username)
    {
        return await _context.Users.Where(u => u.Username == username).FirstOrDefaultAsync();
    }

    public async Task RegisterNewUser(User user)
    {
        _context.Users.Add(user);

    }
}
