using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{

    [HttpGet(Name = "GetTestAutoGenApi")]
    public string TestAutoGenApi()
    {
        return "Autogenereradfil funkar!";
    }
}
