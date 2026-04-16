using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[Route("api/[controller]")]

public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginDto request)
    {
        var result = await userService.LoginAsync(request);
        
        if (result.Success)
        {
            return Ok(result.Data);
        }

        return result.Error switch
        {
            ServiceError.NotFound => NotFound(result.ErrorMessage),
            ServiceError.Forbidden => StatusCode(403, result.ErrorMessage),
            _ => BadRequest(result.ErrorMessage)
        };
    }
}
