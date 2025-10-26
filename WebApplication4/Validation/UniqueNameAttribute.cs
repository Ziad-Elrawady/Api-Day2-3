using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WebApplication4.Context;

namespace WebApplication4.Validation
{ 
    public class UniqueNameAttribute:ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var db = validationContext.GetService(typeof(StudentContext)) as StudentContext;

            var name = value?.ToString();

            var exists= db.Departments.Any(d => d.Name == name);
            if (exists) 
            {
                return new ValidationResult("Department name must be unique");
            }
            return ValidationResult.Success;
        }
    }
}
