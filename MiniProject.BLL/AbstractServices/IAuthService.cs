using MiniProject.DAL.Entities;
namespace MiniProject.BLL.Services;

public interface IAuthService
{
    Task<(string? Token, User? User)> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default);
}