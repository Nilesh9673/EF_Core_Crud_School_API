using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        [Required, StringLength(50)]
        public string? Name { get; set; }

        [Required, StringLength(100)]
        public string Subject { get; set; } = string.Empty;
        //many to many
        public ICollection<Student> Students { get; set; } = new List<Student>();

    }
}
