using Microsoft.AspNetCore.Mvc;
using MiniProject.API.Models;
using MiniProject.API.Models.Auth;
using MiniProject.BLL.Services;
namespace MiniProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;

    public AuthController(IAuthService authService, IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        var (token, user) = await _authService.AuthenticateAsync(request.Username, request.Password, cancellationToken);
        if (token == null || user == null)
        {
            return BadRequest(ApiResponse<LoginResponseDto>.BadRequest("Invalid credentials", "AUTH_INVALID_CREDENTIALS"));
        }

        var expiryMinutes = int.TryParse(_configuration["JwtSettings:ExpiryMinutes"], out var m) ? m : 60;
        var response = new LoginResponseDto
        {
            Token = token,
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role.ToString(),
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(expiryMinutes)
        };

        return Ok(ApiResponse<LoginResponseDto>.Ok(response, "Login successful", "AUTH_SUCCESS"));
    }
}