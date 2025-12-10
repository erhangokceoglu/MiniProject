using System.ComponentModel.DataAnnotations;
namespace MiniProject.DAL.Entities;

public class Course : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(100)]
    public string Instructor { get; set; } = null!;

    [Required]
    public decimal Price { get; set; }
}