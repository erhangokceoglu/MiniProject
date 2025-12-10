using Microsoft.EntityFrameworkCore;
using MiniProject.DAL.Entities;
namespace MiniProject.DAL.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<UserCourse> UserCourses { get; set; } = null!;
    public DbSet<LiveLessonRequest> LiveLessonRequests { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).IsRequired();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(c => c.Title).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Description).HasMaxLength(1000);
            entity.Property(c => c.Instructor).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<UserCourse>(entity =>
        {
            entity.HasIndex(uc => new { uc.UserId, uc.CourseId }).IsUnique();
            entity.Property(uc => uc.PurchasedAt).IsRequired();
        });

        modelBuilder.Entity<LiveLessonRequest>(entity =>
        {
            entity.Property(l => l.Title).IsRequired().HasMaxLength(200);
            entity.Property(l => l.Description).HasMaxLength(2000);
            entity.Property(l => l.Status).IsRequired();
            entity.HasIndex(l => l.StudentId);
            entity.HasIndex(l => l.AssignedInstructorId);
        });
    }
}