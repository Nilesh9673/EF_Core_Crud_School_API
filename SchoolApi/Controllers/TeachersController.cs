using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Dtos;
using SchoolApi.Models;

namespace SchoolApi.Controllers
{
    public class TeachersController : ControllerBase
    {
        private readonly SchoolContext _SchoolContext;
        public TeachersController(SchoolContext SchoolContext)
        {
            _SchoolContext = SchoolContext;
        }
        // GET: api/teachers
        [HttpGet("GetAll/Teachers")]
        public async Task<IActionResult> GetAll()
        {
            var teachers = await _SchoolContext.Teachers
                .Include(t => t.Students)
                .ToListAsync();

            return Ok(teachers);
        }


        // GET: api/teachers/5
        [HttpGet("GetById/Teachers/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var teacher = await _SchoolContext.Teachers
                .Include(t => t.Students)
                .FirstOrDefaultAsync(t => t.TeacherId == id);

            if (teacher == null)
                return NotFound();

            return Ok(teacher);
        }

        [HttpPost("SaveTeachers")] //FromBody
        public async Task<IActionResult> Create([FromBody] TeacherDto dto)
        {
            var teacher = new Teacher
            {
                Name = dto.TeacherName,
                Subject = dto.Subject
            };
            _SchoolContext.Teachers.Add(teacher);
            await _SchoolContext.SaveChangesAsync();
            return Ok(teacher);
        }

        // PUT: api/teachers/5
        [HttpPut("UpdateTeachers/{id}")]
        public async Task<IActionResult> Update([FromBody]  Teacher teacher, int id)
        {
            if (id != teacher.TeacherId)
                return BadRequest();

            _SchoolContext.Entry(teacher).State = EntityState.Modified;
            await _SchoolContext.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/teachers/5
        [HttpDelete("DeleteTeachers/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await _SchoolContext.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            _SchoolContext.Teachers.Remove(teacher);
            await _SchoolContext.SaveChangesAsync();

            return NoContent();
        }



        [HttpGet("GetAllTeachers")]
        public IActionResult GetAllTeachers() => Ok(_SchoolContext.Teachers.ToList());
    }
}
