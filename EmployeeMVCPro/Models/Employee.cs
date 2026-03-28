using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeMVCPro.Models
{
    public class Employee
    {
        public int EmpId { get; set; }

        [Required(ErrorMessage = "Enter Employee Name")]
        public string EmpName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter Valid Age")]
        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int? Age { get; set; }

        [Required(ErrorMessage = "Enter a Gender")]
        public string Gender { get; set; }= string.Empty;

        [Required(ErrorMessage = "Enter a Salary")]
        [Range(typeof(decimal), "1", "100000000")]
        [Column(TypeName = "decimal(18,2)")]   
        public decimal? Salary { get; set; }

        [Required(ErrorMessage = "Enter Department")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter Valid Username")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter Valid Password")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&]).+$",
        ErrorMessage = "Password must contain at least one uppercase, one lowercase, one number and one special character")]
        public string Password { get; set; } = string.Empty;
    }
}