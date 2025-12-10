using MiniProject.BLL.DTOs.HelperDtos;
namespace MiniProject.API.Models;

public class CourseDto : BaseDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string Instructor { get; set; } = null!;
    public decimal Price { get; set; }
}