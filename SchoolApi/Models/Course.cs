using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [StringLength(100)]
        public string CourseName { get; set; } = string.Empty;

        // Many-to-Many
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
