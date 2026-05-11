using System.ComponentModel.DataAnnotations;

namespace examensarbete_km.shared.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "E-postadressen saknas.")]
    [EmailAddress(ErrorMessage = "Ogiltigt format för e-post.")]
    public required string Email { get; set; }
    
    [Required(ErrorMessage = "Lösenordet saknas.")]
    [MinLength(6, ErrorMessage = "Lösenordet måste vara minst 6 tecken.")]
    public required string Password { get; set; }
}
