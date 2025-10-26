using Microsoft.EntityFrameworkCore;
using WebApplication4.Validation;


namespace WebApplication4.Models
{ 
    public class Department
    {
        public int Id { get; set; }
        [UniqueName]
        public string? Name { get; set; }
        [OnlyLetters]
        public string? Maneger { get; set; }
        public string? location { get; set; }
    }
}
