using System.ComponentModel.DataAnnotations.Schema;
namespace MiniProject.DAL.Entities;

public class UserCourse : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }

    public DateTime PurchasedAt { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    [ForeignKey(nameof(CourseId))]
    public Course? Course { get; set; }
}