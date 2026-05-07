using examensarbete_km.application.Interfaces;
using examensarbete_km.shared.DTOs;
using Examensarbete_KM.Server.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BerryController(IBerryService berryService) : ErrorHelper
{
    [HttpGet(nameof(GetBerryTypes))]
    [ProducesResponseType(typeof(IEnumerable<BerryTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBerryTypes()
    {
        var result = await berryService.GetBerryTypesAsync();
        return FromResult(result);
    }

    [HttpGet(nameof(GetBerryQuantityTypes))]
    [ProducesResponseType(typeof(IEnumerable<BerryQuantityDto>), StatusCodes.Status200OK)]
    public IActionResult GetBerryQuantityTypes()
    {
        var result = berryService.GetBerryQuantityTypes();
        return FromResult(result);
    }

    [HttpPost(nameof(AddNewBerryLocation))]
    public async Task<IActionResult> AddNewBerryLocation([FromBody] BerryLocationToCreateDto dto)
    {
        var result = await berryService.AddNewBerryLocationAsync(dto);

        return FromResult(result);
    }

    [HttpGet("features/user/{userId}")]
    [ProducesResponseType(typeof(IEnumerable<BerryGeoJsonDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUserFeatures(int userId)
    {
        var result = await berryService.GetBerryLocationsGeoJsonByUserIdAsync(userId);
        return FromResult(result);
    }

    [HttpGet(nameof(GetBerryLocationsForUser))]
    [ProducesResponseType(typeof(IEnumerable<BerryLocationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBerryLocationsForUser(int userId)
    {
        var result = await berryService.GetBerryLocationsByUserIdAsync(userId);

        return FromResult(result);
    }

    [HttpDelete(nameof(DeleteBerryLocation))]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteBerryLocation(int berryLocationId, int userId)
    {
        var result = await berryService.DeleteBerryLocationAsync(berryLocationId, userId);

        return FromResult(result);
    }

    [HttpPut(nameof(UpdateBerryLocation))]
    [ProducesResponseType(typeof(BerryLocationDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateBerryLocation(int userId, BerryLocationDto berryLocationDto)
    {
        var result = await berryService.UpdateBerryLocationAsync(userId, berryLocationDto);

        return FromResult(result);
    }
}
