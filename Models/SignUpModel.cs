using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LeaveManage.Models
{
    public class SignUpModel 
    {
        [Required(ErrorMessage = "Full Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Employee ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be Valid")]
        public int EmployeeId { get; set; }
    }
}
