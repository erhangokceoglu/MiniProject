using MiniProject.BLL.AbstractServices;
using MiniProject.BLL.Services;
using MiniProject.DAL.AbstractRepositories;
using MiniProject.DAL.Entities;
namespace MiniProject.BLL.ConcreteServices;

public class PurchaseService : IPurchaseService
{
    private readonly IUnitOfWork _uow;
    private readonly IIyzicoPaymentService _iyzico;

    public PurchaseService(IUnitOfWork uow, IIyzicoPaymentService iyzico)
    {
        _uow = uow;
        _iyzico = iyzico;
    }

    public async Task<bool> PurchaseCourseAsync(Guid userId, Guid courseId, string paymentMethodNonce, CancellationToken cancellationToken = default)
    {
        var userRepo = _uow.GetRepository<User>();
        var courseRepo = _uow.GetRepository<Course>();
        var userCourseRepo = _uow.GetRepository<UserCourse>();

        var user = await userRepo.SingleOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        if (user == null) return false;

        var course = await courseRepo.SingleOrDefaultAsync(c => c.Id == courseId && !c.IsDeleted);
        if (course == null) return false;

        var existing = await userCourseRepo.FindAsync(uc => uc.UserId == userId && uc.CourseId == courseId);
        if (existing != null && existing.Any()) return false;

        // Call iyzico adapter
        var paymentSuccessful = await _iyzico.ProcessPaymentAsync(userId, courseId, course.Price, paymentMethodNonce, cancellationToken);

        if (!paymentSuccessful) return false;

        var userCourse = new UserCourse
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CourseId = courseId,
            PurchasedAt = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };

        await userCourseRepo.AddAsync(userCourse);
        await _uow.CompleteAsync();
        return true;
    }

    public async Task<IEnumerable<Course>> GetPurchasedCoursesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var userCourseRepo = _uow.GetRepository<UserCourse>();
        var courseRepo = _uow.GetRepository<Course>();

        var userCourses = await userCourseRepo.FindAsync(uc => uc.UserId == userId);
        var courseIds = userCourses.Select(uc => uc.CourseId).Distinct().ToList();

        if (!courseIds.Any())
            return Enumerable.Empty<Course>();

        // Get courses by ids
        var courses = await courseRepo.FindAsync(c => courseIds.Contains(c.Id) && !c.IsDeleted);
        return courses;
    }
}