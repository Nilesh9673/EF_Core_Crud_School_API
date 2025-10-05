namespace SchoolApi.Dtos
{
    public class StudentRequestDto
    {
        public string StudentName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int TeacherId { get; set; }
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public List<int>? CourseIds { get; set; }
    }
}
