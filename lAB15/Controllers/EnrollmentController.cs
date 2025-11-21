using lAB15.Entities;
using lAB15.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace lAB15.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly SchoolContext _context;

        public EnrollmentController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet("by-course")]
        public IActionResult GetByCourse(string courseName)
        {
            var list = _context.Enrollments
                .Where(e => e.Course.Name.Contains(courseName))
                .Select(e => new
                {
                    EnrollmentId = e.EnrollmentId,
                    e.Date,

                    Student = new
                    {
                        e.Student.StudentId,
                        e.Student.FirstName,
                        e.Student.LastName,
                        e.Student.Email,
                        e.Student.Phone
                    },

                    Course = new
                    {
                        e.Course.CourseId,
                        e.Course.Name,
                        e.Course.Credit,
                        e.Course.Active
                    }
                })
                .OrderBy(e => e.Course.Name)
                .ThenBy(e => e.Student.LastName)
                .ToList();

            return Ok(list);
        }

        [HttpGet("by-grade")]
        public IActionResult GetByGrade(int gradeId)
        {
            var list = _context.Enrollments
                .Where(e => e.Student.GradeId == gradeId)
                .Select(e => new
                {
                    EnrollmentId = e.EnrollmentId,
                    e.Date,

                    Student = new
                    {
                        e.Student.StudentId,
                        e.Student.FirstName,
                        e.Student.LastName,
                        e.Student.Email,
                        e.Student.Phone,
                        Grade = new
                        {
                            e.Student.Grade.GradeId,
                            e.Student.Grade.Name,
                            e.Student.Grade.Description,
                            e.Student.Grade.Active
                        }
                    },

                    Course = new
                    {
                        e.Course.CourseId,
                        e.Course.Name,
                        e.Course.Credit,
                        e.Course.Active
                    }
                })
                .OrderBy(e => e.Course.Name)
                .ThenBy(e => e.Student.LastName)
                .ToList();

            return Ok(list);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(EnrollmentRequest request)
        {
            var e = new Enrollment
            {
                Date = request.Date,
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                Active = true
            };

            _context.Enrollments.Add(e);
            _context.SaveChanges();

            return Ok(new EnrollmentResponse
            {
                EnrollmentId = e.EnrollmentId,
                Date = e.Date,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                Active = e.Active
            });
        }

        // READ ALL (ONLY ACTIVE)
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _context.Enrollments
                .Where(e => e.Active)
                .Select(e => new EnrollmentResponse
                {
                    EnrollmentId = e.EnrollmentId,
                    Date = e.Date,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    Active = e.Active
                })
                .ToList();

            return Ok(list);
        }

        // READ ONE
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var e = _context.Enrollments
                .FirstOrDefault(e => e.EnrollmentId == id && e.Active);

            if (e == null)
                return NotFound();

            return Ok(new EnrollmentResponse
            {
                EnrollmentId = e.EnrollmentId,
                Date = e.Date,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                Active = e.Active
            });
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, EnrollmentRequest request)
        {
            var e = _context.Enrollments
                .FirstOrDefault(e => e.EnrollmentId == id && e.Active);

            if (e == null)
                return NotFound();

            e.Date = request.Date;
            e.StudentId = request.StudentId;
            e.CourseId = request.CourseId;

            _context.SaveChanges();

            return Ok("Updated");
        }

        // DELETE LOGICO
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var e = _context.Enrollments
                .FirstOrDefault(e => e.EnrollmentId == id && e.Active);

            if (e == null)
                return NotFound();

            e.Active = false;
            _context.SaveChanges();

            return Ok("Soft Deleted");
        }
    }
}
