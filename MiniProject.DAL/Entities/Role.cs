using MiniProject.DAL.Enums;
using System.ComponentModel.DataAnnotations;
namespace MiniProject.DAL.Entities;

public class User : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    [Required]
    public Role Role { get; set; }
}