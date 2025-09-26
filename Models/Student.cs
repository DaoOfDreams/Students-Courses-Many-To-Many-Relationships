using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Key]
        
        public int StudentId { get; set; }
        public string? Name { get; set; }

        public List<Course> Courses { get; set; }
    }
}
