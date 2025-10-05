namespace SchoolApi.Dtos
{
    public class StudentResponseDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public List<string> Courses { get; set; } = new();
    }
}
