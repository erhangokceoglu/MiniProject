using MiniProject.DAL.Entities;
namespace MiniProject.BLL.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}