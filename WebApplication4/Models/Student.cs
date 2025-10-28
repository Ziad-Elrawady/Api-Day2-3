using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace WebApplication4.Models
{
    public class Student
    {
        [Key]
        public int Ssn { get; set; }

        [Display(Name = "Full Name")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Name must between 3 and 20 char")]
        public string Name { get; set; }

        [Range(18, 24, ErrorMessage = "Age must between 18 and 24")]
        public int Age { get; set; }

        [RegularExpression("[a-zA-Z]+", ErrorMessage = "Address must be character only ")]
        public string? Address { get; set; }

        [RegularExpression(@".+\.(jpg|png)$", ErrorMessage = "The link must point to a jpg or png image only")]
        public string? Image { get; set; }

        [RegularExpression("[MFmf]", ErrorMessage = "Gender must be M or F only.")]
        public string? Gender { get; set; }

        public int? DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public virtual Department? Department { get; set; }


    }
}
