using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Context;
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

        [HttpPost("AddV1")]
        //[LocationFilter]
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
