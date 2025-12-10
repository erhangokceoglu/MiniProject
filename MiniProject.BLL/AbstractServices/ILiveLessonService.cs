using MiniProject.DAL.Entities;
namespace MiniProject.BLL.Services;

public interface ILiveLessonService
{
    Task<LiveLessonRequest> CreateRequestAsync(Guid studentId, string title, string? description = null, DateTime? preferredAtUtc = null, CancellationToken cancellationToken = default);

    Task<IEnumerable<LiveLessonRequest>> GetRequestsByStudentAsync(Guid studentId, CancellationToken cancellationToken = default);

    Task<IEnumerable<LiveLessonRequest>> GetAssignedRequestsForInstructorAsync(Guid instructorId, CancellationToken cancellationToken = default);
}