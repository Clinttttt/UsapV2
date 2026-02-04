using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UsapV2.Shared.Common;

namespace UsapV2.Api.Shared
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {

        protected ActionResult<T> HandleResponse<T>(Result<T> result)
        {
            if (result.IsSuccess)
                return Ok(result.Value);
            return result.StatusCode switch
            {
                400 => BadRequest(),
                404 => NotFound(),
                401 => Unauthorized(),
                403 => Forbid(),
                409 => Conflict(),
                204 => NoContent(),
                500 => StatusCode(500, "Internal Server Error"),
                _ => BadRequest()
            };
        }
    }
}

