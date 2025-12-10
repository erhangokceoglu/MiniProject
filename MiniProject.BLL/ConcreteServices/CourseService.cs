using Microsoft.EntityFrameworkCore;
using MiniProject.DAL.AbstractRepositories;
using MiniProject.DAL.Entities;
namespace MiniProject.BLL.Services;

public class CourseService : ICourseService
{
    private readonly IUnitOfWork _uow;

    public CourseService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<Course>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var repo = _uow.GetRepository<Course>();
        return await repo.GetAllAsync()
                         .Where(c => c.IsActive && !c.IsDeleted)
                         .ToListAsync(cancellationToken);
    }

    public async Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var repo = _uow.GetRepository<Course>();
        return await repo.SingleOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
    }
}