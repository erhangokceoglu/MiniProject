using MiniProject.BLL.DTOs.HelperDtos;
namespace MiniProject.BLL.DTOs.LiveLessonDtos;

public class LiveLessonResponseDto : BaseDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime? PreferredAtUtc { get; set; }
    public string Status { get; set; } = null!;
    public Guid? AssignedInstructorId { get; set; }
    public string? AssignedInstructorName { get; set; }
    public DateTime? NotifiedAtUtc { get; set; }
    public string? NotificationMessage { get; set; }
}
