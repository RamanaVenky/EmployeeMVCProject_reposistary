using System.ComponentModel.DataAnnotations;

namespace EmployeeMVCPro.Models
{
    public class Login
    {
        [Required(ErrorMessage = "Enter Valid Username")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter Valid Password")]
        public string Password { get; set; } = string.Empty;
    }
}