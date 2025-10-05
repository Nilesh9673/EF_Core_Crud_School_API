using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Models;

namespace SchoolApi.Controllers
{
    public class CoursesController : ControllerBase
    {
        private readonly SchoolContext _SchoolContext;
        public CoursesController(SchoolContext SchoolContext)
        {
            _SchoolContext = SchoolContext;
        }

        [HttpGet("GetAll/Courses")]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _SchoolContext.Courses
                .Include(c => c.Students)
                .ToListAsync();

            return Ok(courses);
        }

        // GET: api/courses/5
        [HttpGet("GetById/Courses/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _SchoolContext.Courses
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        // POST: api/courses
        [HttpPost("SaveCourses")]
        public async Task<IActionResult> Create([FromBody] Course course)
        {
            _SchoolContext.Courses.Add(course);
            await _SchoolContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = course.CourseId }, course);
        }

        // PUT: api/courses/5
        [HttpPut("UpdateCourses/{id}")]
        public async Task<IActionResult> Update([FromBody] Course course, int id)
        {
            if (id != course.CourseId)
                return BadRequest();

            _SchoolContext.Entry(course).State = EntityState.Modified;
            await _SchoolContext.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/courses/5
        [HttpDelete("DeleteCourses/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _SchoolContext.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            _SchoolContext.Courses.Remove(course);
            await _SchoolContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
