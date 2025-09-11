using Microsoft.AspNetCore.Mvc;
using OrderService.Business.Services;
using OrderService.Domain;



namespace OrderService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService) => _authService = authService;

    public record LoginRequest(string Username, string Password);

    [HttpPost("login")]
    public async Task<ActionResult<BaseResponse<object>>> Login([FromBody] LoginRequest req)
    {
        try
        {
            var token = await _authService.LoginAsync(req.Username, req.Password);
            return Ok(BaseResponse<object>.Success(new { token }, "Login successful"));
        }
        catch (Exception ex)
        {
            return Unauthorized(BaseResponse<object>.Fail(ex.Message));
        }
    }

    

    [HttpGet("generate-hash/{password}")]
    public IActionResult GenerateHash(string password)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(password);
        return Ok(new { password, hash });
    }

}
