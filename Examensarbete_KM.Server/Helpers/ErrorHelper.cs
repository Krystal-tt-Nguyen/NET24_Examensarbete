using examensarbete_km.application.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Examensarbete_KM.Server.Helpers;

public class ErrorHelper : ControllerBase
{
    protected IActionResult FromResult<T>(ServiceResult<T> result)
    {
        if (result.Success)
        {
            return Ok(result.Data);
        }

        return result.Error switch
        {
            ServiceError.Conflict => Conflict(result.ErrorMessage),
            ServiceError.NotFound => NotFound(result.ErrorMessage),
            ServiceError.Forbidden => Forbid(result.ErrorMessage),
            ServiceError.Unauthorized => Unauthorized(result.ErrorMessage),
            _ => StatusCode(500, result.ErrorMessage)
        };
    }
}
