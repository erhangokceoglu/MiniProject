namespace MiniProject.API.Models.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = null!;
    public Guid UserId { get; set; }
    public string Username { get; set; } = null!;
    public string Role { get; set; } = null!;
    public DateTime ExpiresAtUtc { get; set; }
}