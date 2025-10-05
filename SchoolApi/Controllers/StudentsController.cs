using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Dtos;
using SchoolApi.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SchoolApi.Controllers
{
    public class StudentsController : ControllerBase
    {
       private readonly SchoolContext _SchoolContext;
        public StudentsController(SchoolContext SchoolContext)
        {
            _SchoolContext = SchoolContext;
        }

        [HttpGet("GetAll/Student")]
        public async Task<IActionResult> GetAll()
        {
            var student = await _SchoolContext.Students
                                .Include( s => s.Address)
                                .Include(s=> s.Teacher)
                                .Include(s=>s.Courses)
                                .ToListAsync();
            if (student == null) return NotFound();
            return Ok(student);
            return Ok(student.Select(s => new
            {
                s.StudentId,
                s.StudentName,
                s.Age,
                Name = s.Teacher.Name,
                //Address = new {s.Address.City, s.Address.State},
                Course = s.Courses.Select(c=>c.CourseName)
            }));
        }

        [HttpGet("GetById/Student/{Id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _SchoolContext.Students
                .Include(s => s.Address)
                .Include(s => s.Teacher)
                .Include(s => s.Courses)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        [HttpPost("SaveStudent")]
        public async Task<IActionResult> SaveStudent([FromBody] StudentRequestDto student)

        {
            // Validate Teacher
            var teacher = await _SchoolContext.Teachers.FindAsync(student.TeacherId);
            if (teacher == null) return BadRequest("Invalid TeacherId.");

            // Validate Courses

            var course = await _SchoolContext.Courses
                        .Where(c=> student.CourseIds.Contains(c.CourseId)).ToListAsync();

            if(course.Count != student.CourseIds.Count)  return BadRequest("One or more CourseIds are invalid.");
          

            // Create Student
            var ostudent = new Student
            {
                StudentName = student.StudentName,
                Age = student.Age,
                TeacherId = student.TeacherId
            };

            _SchoolContext.Students.Add(ostudent);
            await _SchoolContext.SaveChangesAsync();

            var address = new Address { City = student.City, State = student.State, StudentId = ostudent.StudentId };
            _SchoolContext.Addresses.Add(address);
            await _SchoolContext.SaveChangesAsync();

            var response = new StudentResponseDto
            {
                StudentId = ostudent.StudentId,
                StudentName = ostudent.StudentName,
                Age = ostudent.Age,
                TeacherName = teacher.Name,
                City = address.City,
                State = address.State,
                Courses = course.Select(c => c.CourseName).ToList()
            };

            return Ok(response);    

            //_SchoolContext.Students.Add(student);
            //await _SchoolContext.SaveChangesAsync();
            //return CreatedAtAction(nameof(GetById), new { id = student.StudentId }, student);
        }

        [HttpPut("UpdateStudent/{id}")]
        public async Task<IActionResult> UpdateStudent(int id, Student updatedStudent)
        {
            if (id != updatedStudent.StudentId)
                return BadRequest();

            _SchoolContext.Entry(updatedStudent).State = EntityState.Modified;
            await _SchoolContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("DeleteStudent/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _SchoolContext.Students.FindAsync(id);
            if (student == null)
                return NotFound();
            _SchoolContext.Students.Remove(student);
            await _SchoolContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
