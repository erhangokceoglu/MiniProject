namespace MiniProject.API.Models;

public class LiveLessonCreateRequestDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime? PreferredAtUtc { get; set; }
}