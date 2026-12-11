
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // In-memory student collection
        private static readonly List<Student> students =
            new List<Student>
            {
                new Student
                {
                    Id = 1,
                    Name = "Arjun",
                    Department = "Computer Science"
                },
                new Student
                {
                    Id = 2,
                    Name = "Priya",
                    Department = "Information Technology"
                },
                new Student
                {
                    Id = 3,
                    Name = "Karthik",
                    Department = "Electronics"
                }
            };

        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = students
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound(new
                {
                    Message = "Student not found."
                });
            }

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (student.Id <= 0 ||
                string.IsNullOrWhiteSpace(student.Name) ||
                string.IsNullOrWhiteSpace(student.Department))
            {
                return BadRequest(new
                {
                    Message = "Valid student details are required."
                });
            }

            if (students.Any(s => s.Id == student.Id))
            {
                return Conflict(new
                {
                    Message = "Student ID already exists."
                });
            }

            students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound(new
                {
                    Message = "Student not found."
                });
            }

            students.Remove(student);

            return Ok(new
            {
                Message = "Student deleted successfully."
            });
        }
    }
}
