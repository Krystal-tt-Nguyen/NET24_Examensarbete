using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;
using Examensarbete_KM.Server.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/[controller]")]
public class UserController(ITokenService tokenService, IUserService userService) : ErrorHelper
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginDto request)
    {
        var result = await userService.LoginAsync(request);
        if (!result.Success || result.Data == null)
        {
            return FromResult(result);
        }

        var token = tokenService.CreateToken(result.Data);
        return Ok(new
        {
            Username = result.Data.Username,
            Token = token
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterNewUser(UserToCreateDto userToCreate)
    {
        var result = await userService.RegisterNewUserAsync(userToCreate);

        return FromResult(result);
    }
}
