using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using WebApplication4.Context;
using WebApplication4.DTO;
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
            var stud = st.Students.Include(s => s.Department).Select(s=>new StudentDTO
            {
                Name = s.Name,
                Age = s.Age,
                Address = s.Address,
                Image = s.Image,
                Gender = s.Gender,
                Department = s.Department != null ? s.Department.Name : "No Department"

            }).ToList();

            if ( stud.Count == 0 )
            {
                return NotFound(new { message = "No students found" });
            }

            return Ok(new { student = stud, message = "All student is Found " });
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var stud = st.Students.Include(s => s.Department).Where(s => s.Ssn == id).Select(s => new StudentDTO
            {
                Name = s.Name,
                Age = s.Age,
                Address = s.Address,
                Image = s.Image,
                Gender =s.Gender,
                Department = s.Department!= null ? s.Department.Name : "No Department"
            }).FirstOrDefault();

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
        public IActionResult AddStudent(StudentDTO dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Invalid student data"});
            }

            var student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                Address = dto.Address,
                Image = dto.Image,
                Gender = dto.Gender,
                DepartmentId = st.Departments
                    .Where(d => d.Name == dto.Department)
                    .Select(d => d.Id)
                    .FirstOrDefault()
            };

            if (student.DepartmentId == 0)
            {
                return BadRequest(new { message = "Invalid Department Name" });
            }

            st.Students.Add(student);
            st.SaveChanges();

            return Ok(dto);
        }


        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] StudentDTO dto)
        {
            var student = st.Students.FirstOrDefault(s => s.Ssn == id);
            if (student == null)
                return NotFound(new { message = $"Student with ID {id} not found." });

            student.Name = dto.Name ?? student.Name;
            student.Age = dto.Age != 0 ? dto.Age : student.Age;
            student.Address = dto.Address ?? student.Address;
            student.Image = dto.Image ?? student.Image;
            student.Gender = dto.Gender ?? student.Gender;
            dto.Department = st.Departments
                .Where(d => d.Id == student.DepartmentId)
                .Select(d => d.Name)
                .FirstOrDefault();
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
