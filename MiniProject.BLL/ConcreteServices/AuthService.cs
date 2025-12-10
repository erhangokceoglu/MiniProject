using Microsoft.EntityFrameworkCore;
using MiniProject.DAL.AbstractRepositories;
using MiniProject.DAL.Data;
using MiniProject.DAL.Entities;
namespace MiniProject.BLL.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;

    public AuthService(IUnitOfWork uow, ITokenService tokenService)
    {
        _uow = uow;
        _tokenService = tokenService;
    }

    public async Task<(string? Token, User? User)> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var repo = _uow.GetRepository<User>();
        var user = await repo.SingleOrDefaultAsync(u => u.Username == username);
        if (user == null || !SeedData.VerifyPassword(user.PasswordHash, password))
        {
            return (null, null);
        }

        var token = _tokenService.GenerateToken(user);
        return (token, user);
    }
}