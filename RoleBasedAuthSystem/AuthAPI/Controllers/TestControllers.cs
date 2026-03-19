using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            return Ok("Hello Admin!");
        }

        [HttpGet("staff")]
        [Authorize(Roles = "Admin,Staff")]
        public IActionResult StaffAccess()
        {
            return Ok("Hello Staff or Admin!");
        }

        [HttpGet("user")]
        [Authorize]
        public IActionResult UserAccess()
        {
            return Ok("Hello User!");
        }
    }
}