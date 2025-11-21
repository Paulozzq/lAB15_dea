using lAB15.Entities;
using lAB15.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace lAB15.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeController : ControllerBase
    {
        private readonly SchoolContext _context;

        public GradeController(SchoolContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(GradeRequest request)
        {
            var grade = new Grade
            {
                Name = request.Name,
                Description = request.Description,
                Active = true
            };

            _context.Grades.Add(grade);
            _context.SaveChanges();

            return Ok(new GradeResponse
            {
                GradeId = grade.GradeId,
                Name = grade.Name,
                Description = grade.Description,
                Active = grade.Active
            });
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _context.Grades
                .Where(g => g.Active)
                .Select(g => new GradeResponse
                {
                    GradeId = g.GradeId,
                    Name = g.Name,
                    Description = g.Description,
                    Active = g.Active
                })
                .ToList();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.GradeId == id && g.Active);

            if (grade == null)
                return NotFound();

            return Ok(new GradeResponse
            {
                GradeId = grade.GradeId,
                Name = grade.Name,
                Description = grade.Description,
                Active = grade.Active
            });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, GradeRequest request)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.GradeId == id && g.Active);

            if (grade == null)
                return NotFound();

            grade.Name = request.Name;
            grade.Description = request.Description;

            _context.SaveChanges();

            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.GradeId == id && g.Active);

            if (grade == null)
                return NotFound();

            grade.Active = false;
            _context.SaveChanges();

            return Ok("Deleted (soft)");
        }
    }
}
