using MiniProject.BLL.Services;
using MiniProject.DAL.AbstractRepositories;
using MiniProject.DAL.Entities;
using MiniProject.DAL.Enums;
namespace MiniProject.BLL.ConcreteServices;

public class LiveLessonService : ILiveLessonService
{
    private readonly IUnitOfWork _uow;

    public LiveLessonService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<LiveLessonRequest> CreateRequestAsync(Guid studentId, string title, string? description = null, DateTime? preferredAtUtc = null, CancellationToken cancellationToken = default)
    {
        var userRepo = _uow.GetRepository<User>();
        var requestRepo = _uow.GetRepository<LiveLessonRequest>();

        var student = await userRepo.SingleOrDefaultAsync(u => u.Id == studentId && !u.IsDeleted);
        if (student == null)
            throw new InvalidOperationException("Student not found");

        var request = new LiveLessonRequest
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = description,
            StudentId = studentId,
            PreferredAtUtc = preferredAtUtc,
            Status = LiveLessonStatus.Pending,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };

        // Find first available instructor
        var instructors = await userRepo.FindAsync(u => u.Role == Role.Instructor && u.IsActive && !u.IsDeleted);
        var instructor = instructors.FirstOrDefault();

        if (instructor != null)
        {
            request.AssignedInstructorId = instructor.Id;
            request.AssignedInstructorName = instructor.Username;
            request.Status = LiveLessonStatus.Assigned;
            request.NotifiedAtUtc = DateTime.UtcNow;
            request.NotificationMessage = $"Assigned to instructor {instructor.Username}";
        }

        await requestRepo.AddAsync(request);
        await _uow.CompleteAsync();
        return request;
    }

    public async Task<IEnumerable<LiveLessonRequest>> GetRequestsByStudentAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var repo = _uow.GetRepository<LiveLessonRequest>();
        var list = await repo.FindAsync(l => l.StudentId == studentId && !l.IsDeleted);
        return list;
    }

    public async Task<IEnumerable<LiveLessonRequest>> GetAssignedRequestsForInstructorAsync(Guid instructorId, CancellationToken cancellationToken = default)
    {
        var repo = _uow.GetRepository<LiveLessonRequest>();
        var list = await repo.FindAsync(l => l.AssignedInstructorId == instructorId && !l.IsDeleted && l.Status == LiveLessonStatus.Assigned);
        return list;
    }
}