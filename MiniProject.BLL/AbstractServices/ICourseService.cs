using MiniProject.API.Models;
using MiniProject.DAL.Entities;
namespace MiniProject.BLL.Services;

public interface ICourseService
{
    Task<IEnumerable<Course>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}