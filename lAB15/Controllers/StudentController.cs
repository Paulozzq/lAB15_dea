using lAB15.Entities;
using lAB15.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace lAB15.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly SchoolContext _context;

        public StudentController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet("search")]
        public IActionResult Search(string value)
        {
            var students = _context.Students
                .Where(s =>
                    s.FirstName.Contains(value) ||
                    s.LastName.Contains(value) ||
                    s.Email.Contains(value)
                )
                .OrderByDescending(s => s.LastName)
                .Select(s => new StudentResponse
                {
                    StudentId = s.StudentId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Email = s.Email,
                    Phone = s.Phone,
                    GradeId = s.GradeId
                })
                .ToList();

            return Ok(students);
        }

        [HttpGet("by-grade")]
        public IActionResult GetByNameAndGrade(string name, int gradeId)
        {
            var list = _context.Students
                .Where(s => s.FirstName.Contains(name) && s.GradeId == gradeId)
                .Select(s => new
                {
                    s.StudentId,
                    s.FirstName,
                    s.LastName,
                    s.Email,
                    s.Phone,
                    Grade = new
                    {
                        s.Grade.GradeId,
                        s.Grade.Name,
                        s.Grade.Description,
                        s.Grade.Active
                    }
                })
                .OrderByDescending(s => s.Grade.Name)
                .ToList();

            return Ok(list);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(StudentRequest request)
        {
            var student = new Student
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                GradeId = request.GradeId,
                Active = true
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(new StudentResponse
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Phone = student.Phone,
                GradeId = student.GradeId,
                Active = student.Active
            });
        }

        // READ ALL (ONLY ACTIVE)
        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _context.Students
                .Where(s => s.Active)
                .Select(s => new StudentResponse
                {
                    StudentId = s.StudentId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Email = s.Email,
                    Phone = s.Phone,
                    GradeId = s.GradeId,
                    Active = s.Active
                })
                .ToList();

            return Ok(students);
        }

        // READ ONE (ONLY ACTIVE)
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var s = _context.Students
                .FirstOrDefault(s => s.StudentId == id && s.Active);

            if (s == null)
                return NotFound();

            return Ok(new StudentResponse
            {
                StudentId = s.StudentId,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                Phone = s.Phone,
                GradeId = s.GradeId,
                Active = s.Active
            });
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, StudentRequest request)
        {
            var student = _context.Students
                .FirstOrDefault(s => s.StudentId == id && s.Active);

            if (student == null)
                return NotFound();

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            student.Email = request.Email;
            student.Phone = request.Phone;
            student.GradeId = request.GradeId;

            _context.SaveChanges();

            return Ok("Updated");
        }

        // DELETE LOGICO
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = _context.Students
                .FirstOrDefault(s => s.StudentId == id && s.Active);

            if (student == null)
                return NotFound();

            student.Active = false;
            _context.SaveChanges();

            return Ok("Soft Deleted");
        }

    }
}
