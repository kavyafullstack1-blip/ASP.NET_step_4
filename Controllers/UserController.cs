using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_step_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [HttpGet]
        [Route("TestGetUser")]
        public async Task<IActionResult> TestGetUser()
        {
            // Simulate fetching user data
            var user = new List<string>() { "kavya", "keerti" };
            return Ok(user);
        }

        [HttpGet]
        [Route("GetUser")]
        public async Task<IActionResult> GetUser()
        {
            // Simulate fetching user data
            var request=HttpContext.Request;
            var schemeName = request.Scheme;

            var protocolName = request.Protocol;

            var pathName = request.Path;
            var details = new
            {
                schemeName = schemeName,
                protocol = protocolName,
                path = pathName,
            };
            return Ok(details);
        }

    }
}