using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        [HttpGet("links")]
        public IActionResult GetAllLinks()
        {
            return Ok();
        }

        [HttpPost("links/{id:int}/disable")]
        public IActionResult DisableLink(int id)
        {
            return Ok();
        }

        [HttpDelete("links/{id:int}")]
        public IActionResult DeleteAnyLink(int id)
        {
            return Ok();
        }

        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            return Ok();
        }

        [HttpGet("users/{id:int}")]
        public IActionResult GetUserById(int id)
        {
            return Ok();
        }

        [HttpPut("users/{id:int}")]
        public IActionResult UpdateUser(int id, [FromBody] object request)
        {
            return Ok();
        }

        [HttpPost("users/{id:int}/ban")]
        public IActionResult BanUser(int id)
        {
            return Ok();
        }

        [HttpPost("users/{id:int}/unban")]
        public IActionResult UnbanUser(int id)
        {
            return Ok();
        }

        [HttpDelete("users/{id:int}")]
        public IActionResult DeleteUser(int id)
        {
            return Ok();
        }

        [HttpPost("users/{id:int}/reset-password")]
        public IActionResult ResetUserPassword(int id)
        {
            return Ok();
        }

        [HttpPost("users/{id:int}/resend-verification")]
        public IActionResult ResendVerificationEmail(int id)
        {
            return Ok();
        }
    }
