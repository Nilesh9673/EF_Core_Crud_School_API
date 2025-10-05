using SchoolApi.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required, StringLength(50)]
        public string? StudentName { get; set; }
        [Required, Range(5, 100)]
        public int Age {  get; set; }

        // One-to-One mapping
        public Address? Address { get; set; }

        //One-to-Many (Teacher)
      
        public int TeacherId { get; set; }
        [ForeignKey("TeacherId")]
        public Teacher? Teacher { get; set; }

        // Many-to-Many
        public ICollection<Course> Courses { get; set; } = new List<Course>();

    }
}

//Student ↔ Address → One-to-One

//Teacher ↔ Students → One-to-Many

//Student ↔ Course → Many-to-Many
