using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace examensarbete_km.application.Services;

public class TokenService(IConfiguration config) : ITokenService
{
    public string CreateToken(UserDto user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, $"{ user.FirstName} { user.LastName }"),
            new(ClaimTypes.Email, user.Email),
        };

        var keyString = config["Jwt:Key"] 
            ?? throw new InvalidOperationException("JWT Key is missing from configuration! Check your User Secrets.");
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));

        // Defines the signing key and algorithm used to sign the JWT
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        // Create token description
        var tokenDescription = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: credentials
        );

        // Build JWT token
        var token = new JwtSecurityTokenHandler().WriteToken(tokenDescription);
        return token;
    }
}
