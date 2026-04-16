using examensarbete_km.application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[Route("api/[controller]")]

public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
    }
}
