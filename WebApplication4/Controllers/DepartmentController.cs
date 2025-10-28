using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Context;
using WebApplication4.DTO;
using WebApplication4.Filteration;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AddAuthorHeaderFilter]
    public class DepartmentController : ControllerBase
    {
        StudentContext db = new StudentContext();

        [HttpGet]
        public IActionResult GetAll()
        {
            var departments = db.Departments.Include(d => d.Students).Select(d => new DepartmentDTO
            {
                Name = d.Name,
                Maneger = d.Maneger,
                location = d.location,
                NumOfStd = d.Students.Count,
                Students = d.Students.Select(s => s.Name).ToList(),
                message = d.Students.Count > 2 ? "Overloaded" : "We need more students",
                color = d.Students.Count > 2 ? "red" : "green",
               
                }).ToList();

            if (departments.Count == 0)
            {
                return NotFound(new { message = "No departments found" });
            }

            return Ok(new { department = departments, message = "All departments is Found " });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var departments = db.Departments.Include(d => d.Students).FirstOrDefault(d => d.Id == id);

            if (departments == null) 
                return NotFound(new { message = "Department not found" });

            var result = new DepartmentDTO
            {
                Name = departments.Name,
                Maneger = departments.Maneger,
                location = departments.location,
                NumOfStd = departments.Students.Count,
                Students = departments.Students.Select(s => s.Name).ToList(),
                message = departments.Students.Count > 2 ? "Overloaded" : "We need more students",
                color = departments.Students.Count > 2 ? "red" : "green",
            };

            return Ok(new { department = result, message = $"department {departments.Name} is Found" });
        }

        [HttpPost]
        public IActionResult Create(DepartmentDTO dto)
        {
            var department = new Department
            {
                Name = dto.Name,
                Maneger = dto.Maneger,
                location = dto.location
            };
            db.Departments.Add(department);
            db.SaveChanges();

            var deptDto = new DepartmentDTO
            {
                Name = department.Name,
                Maneger = department.Maneger,
                location = department.location,
                NumOfStd = 0,
                Students = new List<string>(),
                color = "green",
                message = $"Department {department.Name} added successfully!"

            };

            return Ok(new { message = "department added successfully", department = deptDto });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id,DepartmentDTO dto)
        {
            var dept = db.Departments.FirstOrDefault(d => d.Id == id);
            if (dept == null)
                return NotFound($"Department with ID {id} not found");

            dept.Name = dto.Name ?? dept.Name;
            dept.Maneger = dto.Maneger ?? dept.Maneger;
            dept.location = dto.location ?? dept.location;

            db.SaveChanges();

            dto.color = "orange";
            dto.message = $"Department {dept.Name} updated successfully!";
            dto.NumOfStd = db.Students.Count(s => s.DepartmentId == dept.Id);
            dto.Students = db.Students
                .Where(s => s.DepartmentId == dept.Id)
                .Select(s => s.Name)
                .ToList();

            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var department = db.Departments.Include(d => d.Students).FirstOrDefault(d => d.Id == id);
            if (department == null)
                return NotFound($"Department with ID {id} not found");

            if (department.Students.Any())
            db.Students.RemoveRange(department.Students);
            db.SaveChanges();
            return Ok(new { departments = department, message = "Deleted Successfully" });
        }


        [HttpPost("AddV1")]
        public IActionResult AddV1([FromBody] Department department)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.Departments.Add(department);
            db.SaveChanges();
            return Ok(department);
        }

        [HttpPost("AddV2")]
        [LocationFilter]
        public IActionResult AddV2([FromBody] Department department)
        {
            db.Departments.Add(department);
            db.SaveChanges();
            return Ok(new { message = "Added via V2", department });
        }
    }
}
