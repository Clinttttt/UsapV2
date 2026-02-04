using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Usap.Shared.Interface;
using UsapV2.Api.Shared;
using UsapV2.Domain.DTO;
using static UserHub;

namespace UsapV2.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsapController(IRespository respository, ILogger<UsapController> logger) : ApiBaseController
    {

        [HttpPost("CreateChat")]
        public async Task<IActionResult> CreateChat([FromBody] MessageRequestDto request, CancellationToken cancellationToken)
        {

            var anonId = Request.Cookies["anon_id"];
            await respository.CreateChat(request, anonId!, cancellationToken);
            return Ok();
        }

        [HttpPost("SetAnonId")]
        public IActionResult SetAnonId()
        {
            var anon_id = Guid.NewGuid().ToString();
            Response.Cookies.Append("anon_id", anon_id, new CookieOptions
            {
                IsEssential = true,
                SameSite = SameSiteMode.None,
                HttpOnly = true,
                Secure = true,
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });
            return Ok(new { anon_id });
        }

        [HttpGet("GetListingAnonymous")]
        public async Task<ActionResult<List<AnonymousDto>>> GetListingAnonymous()
        {
            var anonId = Request.Cookies["anon_id"];
            var request = await respository.GetListingAnonymous(anonId!);
            return HandleResponse(request);
        }

        [HttpGet("GetListingChat")]
        public async Task<ActionResult<ChatDetailsDto>> Listing([FromQuery] string match_id)
        {
            var anonId = Request.Cookies["anon_id"];
            var request = await respository.GetListingChat(match_id, anonId!);
            return Ok(request);
        }
    }
}
