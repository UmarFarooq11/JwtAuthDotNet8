using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuth.Api.Controllers;

[ApiController]
[Route("api/secure")]
public class SecureController : ControllerBase
{
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    {
        return Ok("Admin access granted");
    }

    [HttpGet("user")]
    [Authorize(Roles = "User,Admin")]
    public IActionResult UserAccess()
    {
        return Ok("User access granted");
    }
}
