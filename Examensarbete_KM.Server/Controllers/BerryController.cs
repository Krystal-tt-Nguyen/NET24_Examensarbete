using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;
using Examensarbete_KM.Server.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(IEnumerable<BerryTypeDto>), StatusCodes.Status200OK)]
public class BerryController(IBerryService berryService) : ErrorHelper
{
    [HttpGet(nameof(GetBerryTypes))]
    public async Task<IActionResult> GetBerryTypes()
    {
        var result = await berryService.GetBerryTypesAsync();
        return FromResult(result);
    }
}
