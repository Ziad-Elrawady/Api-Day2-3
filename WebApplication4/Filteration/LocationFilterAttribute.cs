using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.RegularExpressions;
using WebApplication4.Models;

namespace WebApplication4.Filteration
{
    public class LocationFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine("after action excuted ");
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine($"before action excuting{context.ActionDescriptor.DisplayName}");
            var dept = context.ActionArguments["department"] as Department;
            var regex = new Regex("^(EG|USA)$");
            if (dept is null || !regex.IsMatch(dept.location))
            {
                context.ModelState.AddModelError("Location", "Location must be USA or EGY");
                context.Result = new BadRequestObjectResult(context.ModelState);
            }

        }

    }
}
