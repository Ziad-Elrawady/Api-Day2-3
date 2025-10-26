using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace WebApplication4.Validation
{ 
    public class OnlyLettersAttribute:ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var name = value?.ToString();
            if (string.IsNullOrEmpty(name))
                return ValidationResult.Success;

            if (!Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
                return new ValidationResult("Manager name must contain only letters");
            return ValidationResult.Success;

        }
    }
}
