using Microsoft.AspNetCore.Mvc.Rendering;

namespace StudentManagementSystem.Models
{
    public class StudentsViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public List<int> SelectedCourseId { get; set; } = new();
        public List<SelectListItem> Courses { get; set; } = new();

    }
}
