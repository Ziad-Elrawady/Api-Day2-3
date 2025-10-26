using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using WebApplication4.Context;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{ 
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        StudentContext st = new StudentContext();
        [HttpGet]
        public IActionResult GetAll()
        {
            var stud = st.Students.ToList();
            return Ok(new { student = stud, message = "All student is Found " });
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var stud = st.Students.Find(id);
            if (stud == null)
            {
                return NotFound(new { message = "Student not found" });
            }
            return Ok(new { student = stud, message = $"Student {stud.Name} is Found" });
        }

        [HttpGet("{name:alpha}")]
        public IActionResult GetByName(string name)
        {
            var stud = st.Students.FirstOrDefault(s => s.Name == name);
            if (stud == null)
            {
                return NotFound(new { message = "Student not found" });
            }
            return Ok(new { student = stud, message = $"Student {stud.Name} is Found" });
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            st.Students.Add(student);
            st.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = student.Ssn }, "Created Successfully");
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            if (student == null)
                return BadRequest(new { message = "Invalid student data" });

            if (id != student.Ssn)
                return BadRequest(new { message = "Id is not matched" });

            var existingStudent = st.Students.Find(id);
            if (existingStudent == null)
            {
                return NotFound(new { message = "Student not found" });
            }
            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.Address = student.Address;
            existingStudent.Image = student.Image;
            existingStudent.Gender = student.Gender;
            st.SaveChanges();

            return Ok(new { message = "Updated Successfully" });
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var existingStudent = st.Students.Find(id);
            if (existingStudent == null)
            {
                return NotFound(new { message = "Student not found" });
            }
            st.Students.Remove(existingStudent);
            st.SaveChanges();
            return Ok( new { student = existingStudent, message = "Deleted Successfully" } );
        }
    }
}
