using Microsoft.EntityFrameworkCore.Storage;
using MiniProject.DAL.Entities;
namespace MiniProject.DAL.AbstractRepositories;

public interface IUnitOfWork : IAsyncDisposable
{
    IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity;
    Task<int> CompleteAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
