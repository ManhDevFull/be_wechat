using Microsoft.AspNetCore.Mvc;

namespace UserService.Controllers;

[ApiController]
[Route("users")]
public class UserController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetUser(string id)
    {
        return Ok(
            new
            {
                id,
                name = "Test User",
                email = "test@example.com",
            }
        );
    }
}
