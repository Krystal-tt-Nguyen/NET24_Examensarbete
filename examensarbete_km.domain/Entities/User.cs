namespace examensarbete_km.domain.Entities;

public class User
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }  
    public required string PasswordHash { get; set; }

    // En användare kan ha en eller flera bärfynd
    public List<BerryLocation> BerryLocations { get; set; } = [];
}
