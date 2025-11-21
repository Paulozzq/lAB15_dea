using lAB15.Entities;
using lAB15.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace lAB15.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly SchoolContext _context;

        public CourseController(SchoolContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(CourseRequest request)
        {
            var course = new Course
            {
                Name = request.Name,
                Credit = request.Credit,
                Active = true
            };

            _context.Courses.Add(course);
            _context.SaveChanges();

            return Ok(new CourseResponse
            {
                CourseId = course.CourseId,
                Name = course.Name,
                Credit = course.Credit,
                Active = course.Active
            });
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _context.Courses
                .Where(c => c.Active)
                .Select(c => new CourseResponse
                {
                    CourseId = c.CourseId,
                    Name = c.Name,
                    Credit = c.Credit,
                    Active = c.Active
                })
                .ToList();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.CourseId == id && c.Active);

            if (course == null)
                return NotFound();

            return Ok(new CourseResponse
            {
                CourseId = course.CourseId,
                Name = course.Name,
                Credit = course.Credit,
                Active = course.Active
            });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, CourseRequest request)
        {
            var course = _context.Courses.FirstOrDefault(c => c.CourseId == id && c.Active);

            if (course == null)
                return NotFound();

            course.Name = request.Name;
            course.Credit = request.Credit;

            _context.SaveChanges();

            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.CourseId == id && c.Active);

            if (course == null)
                return NotFound();

            course.Active = false;
            _context.SaveChanges();

            return Ok("Deleted (soft)");
        }
    }
}
