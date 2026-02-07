using AuthService.Utils;
using Microsoft.AspNetCore.Mvc;
using UserService.Grpc;

namespace AuthService.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly UserGrpc.UserGrpcClient _userGrpc;

    public AuthController(UserGrpc.UserGrpcClient userGrpc)
    {
        _userGrpc = userGrpc;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        return Ok(new { name = "Test User", email = "test@example.com" });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var passwordHash = PasswordHasher.Hash(req.Password);
        // var passwordHash = req.Password;
        var grpcRes = await _userGrpc.CheckAndCreateUserAsync(
            new CreateUserRequest
            {
                Name = req.Name,
                Phone = req.Phone,
                PasswordHash = passwordHash,
            }
        );
        if (!grpcRes.Success)
            return BadRequest(grpcRes.Error);
        return Ok(new { userId = grpcRes.UserId, next = "/complete-profile" });
    }
}
