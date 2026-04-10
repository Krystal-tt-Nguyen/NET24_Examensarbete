using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{

    [HttpGet("GetTestAutoGenApi")]
    public string TestAutoGenApi()
    {
        return "Autogenereradfil funkar!";
    }

    [HttpGet(nameof(TestAutomatedCodeGen))]
    public string TestAutomatedCodeGen()
    {
        return "Autogenererad fil med automatiserad codegen funkar!";
    }

    [HttpGet(nameof(TestAutomatedCodeGenWithCommand))]
    public string TestAutomatedCodeGenWithCommand()
    {
        return "Autogenererad fil med automatiserad codegen funkar också med command: dotnet build!";
    }
}
