using examensarbete_km.application.Interfaces;
using examensarbete_km.domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace examensarbete_km.infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly BerryContext _context;

    public UserRepository(BerryContext context)
    {
        this._context = context ?? throw new ArgumentNullException(nameof(context));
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
