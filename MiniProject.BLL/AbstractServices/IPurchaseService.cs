using MiniProject.DAL.Entities;
namespace MiniProject.BLL.Services;

public interface IPurchaseService
{
    Task<bool> PurchaseCourseAsync(Guid userId, Guid courseId, string paymentMethodNonce, CancellationToken cancellationToken = default);
    Task<IEnumerable<Course>> GetPurchasedCoursesAsync(Guid userId, CancellationToken cancellationToken = default);
}