using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;
using Examensarbete_KM.Server.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BerryController(IBerryService berryService) : ErrorHelper
{
    [NonAction]
    protected int GetAuthenticatedUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            throw new UnauthorizedAccessException("Ogiltig eller saknad token.");
        }
        return int.Parse(userIdClaim);
    }

    [HttpGet(nameof(GetBerryTypes))]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<BerryTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBerryTypes()
    {
        var result = await berryService.GetBerryTypesAsync();
        return FromResult(result);
    }

    [HttpGet(nameof(GetBerryQuantityTypes))]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<BerryQuantityDto>), StatusCodes.Status200OK)]
    public IActionResult GetBerryQuantityTypes()
    {
        var result = berryService.GetBerryQuantityTypes();
        return FromResult(result);
    }

    [HttpPost(nameof(AddNewBerryLocation))]
    public async Task<IActionResult> AddNewBerryLocation([FromBody] BerryLocationToCreateDto dto)
    {
        dto.UserId = GetAuthenticatedUserId();
        var result = await berryService.AddNewBerryLocationAsync(dto);

        return FromResult(result);
    }

    [HttpGet("features")]
    [ProducesResponseType(typeof(IEnumerable<BerryGeoJsonDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUserFeatures()
    {
        var userId = GetAuthenticatedUserId();
        var result = await berryService.GetBerryLocationsGeoJsonByUserIdAsync(userId);

        return FromResult(result);
    }

    [HttpGet(nameof(GetBerryLocationsForUser))]
    [ProducesResponseType(typeof(IEnumerable<BerryLocationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBerryLocationsForUser()
    {
        var userId = GetAuthenticatedUserId();
        var result = await berryService.GetBerryLocationsByUserIdAsync(userId);

        return FromResult(result);
    }

    [HttpDelete(nameof(DeleteBerryLocation))]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteBerryLocation(int berryLocationId)
    {
        var userId = GetAuthenticatedUserId();
        var result = await berryService.DeleteBerryLocationAsync(berryLocationId, userId);

        return FromResult(result);
    }

    [HttpPut(nameof(UpdateBerryLocation))]
    [ProducesResponseType(typeof(BerryLocationDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateBerryLocation(BerryLocationDto berryLocationDto)
    {
        var userId = GetAuthenticatedUserId();
        var result = await berryService.UpdateBerryLocationAsync(userId, berryLocationDto);

        return FromResult(result);
    }
}
