using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;
using Examensarbete_KM.Server.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[Route("api/[controller]")]

public class UserController(IUserService userService) : ErrorHelper
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginDto request)
    {
        var result = await userService.LoginAsync(request);

        return FromResult(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterNewUser(UserToCreateDto userToCreate)
    {
        var result = await userService.RegisterNewUserAsync(userToCreate);

        return FromResult(result);
    }
}
