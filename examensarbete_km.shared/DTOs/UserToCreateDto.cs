using System.ComponentModel.DataAnnotations;

namespace examensarbete_km.shared.DTOs;

public class UserToCreateDto
{
    [Required(ErrorMessage = "Förnamn är obligatoriskt")]
    public required string FirstName { get; set; }

    [Required(ErrorMessage = "Efternamn är obligatoriskt")]
    public required string LastName { get; set; }

    [Required(ErrorMessage = "Användarnamn är obligatoriskt")]
    public required string Username { get; set; }

    [Required(ErrorMessage = "Email är obligatoriskt")]
    public required string Email { get; set; }

    [Required]
    public HashCode Password { get; set; }
}
