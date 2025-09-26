using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // The Relations are apparently implicitly defined by EF core 5+
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, Name = "Navneet" },
                new Student { StudentId = 2, Name = "Ujjwal" },
                new Student { StudentId = 3, Name = "Bob" },
                new Student { StudentId = 4, Name = "Rob" }
                );

            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, Title = "ML" },
                new Course { CourseId = 2, Title = "AI" },
                new Course { CourseId = 3, Title = "IT" }
                );

            modelBuilder.Entity("CourseStudent").HasData(
                new { StudentsStudentId = 1, CoursesCourseId = 1 },
                new { StudentsStudentId = 1, CoursesCourseId = 2 },
                new { StudentsStudentId = 2, CoursesCourseId = 3 },
                new { StudentsStudentId = 3, CoursesCourseId = 3 },
                new { StudentsStudentId = 4, CoursesCourseId = 1 }
                );

        }

    }
}
