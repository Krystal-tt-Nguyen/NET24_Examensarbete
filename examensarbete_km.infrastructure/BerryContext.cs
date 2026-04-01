using examensarbete_km.domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace examensarbete_km.infrastructure;

public class BerryContext : DbContext
{
    public BerryContext(DbContextOptions<BerryContext> options)
        : base(options)
    {
    }

    public DbSet<BerryLocation> BerryLocations { get; set; }
    public DbSet<BerryType> BerryTypes { get; set; }
    public DbSet<User> Users { get; set; }
    
}
