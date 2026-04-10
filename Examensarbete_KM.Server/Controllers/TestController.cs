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

    [HttpGet(nameof(TEST))]
    public string TEST()
    {
        return "Auto codegen";
    }

    [HttpGet(nameof(FinalTest))]
    public string FinalTest()
    {
        return "Final test of automated npm run codegen";
    }
}
