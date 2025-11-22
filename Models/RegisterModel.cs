using System.ComponentModel.DataAnnotations;

namespace LeaveManage.Models
{
    public class RegisterModel
    {

        [Required(ErrorMessage = "Full Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string Phone { get; set; }

        public bool IsApproved { get; set; } = false;



    }
}
