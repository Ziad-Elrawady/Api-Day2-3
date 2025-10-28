using System.ComponentModel.DataAnnotations;

namespace WebApplication4.DTO
{
    public class DepartmentDTO
    {
        public string? Name { get; set; }
        public string? Maneger { get; set; }
        public string? location { get; set; }
        public int? NumOfStd { get; set; }
        public string? message { get; set; }
        public string? color { get; set; }
        public List<string>? Students { get; set; }
    }
}
