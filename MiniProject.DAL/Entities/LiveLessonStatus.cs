using MiniProject.DAL.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MiniProject.DAL.Entities;


public class LiveLessonRequest : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public Guid StudentId { get; set; }

    public DateTime? PreferredAtUtc { get; set; }

    public LiveLessonStatus Status { get; set; } = LiveLessonStatus.Pending;

    public Guid? AssignedInstructorId { get; set; }

    [MaxLength(200)]
    public string? AssignedInstructorName { get; set; }

    public DateTime? NotifiedAtUtc { get; set; }

    [MaxLength(1000)]
    public string? NotificationMessage { get; set; }

    // navigation props (optional)
    [ForeignKey(nameof(StudentId))]
    public User? Student { get; set; }

    [ForeignKey(nameof(AssignedInstructorId))]
    public User? AssignedInstructor { get; set; }
}