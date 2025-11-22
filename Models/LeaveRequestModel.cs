using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LeaveManage.Models
{
    public class LeaveRequestModel 
    {
            [Required]
            public int EmployeeId { get; set; }

            [Required(ErrorMessage = "Leave Type is required")]
            public string LeaveType { get; set; }

            [Required(ErrorMessage = "From Date is required")]
            [DataType(DataType.Date)]
            public DateTime FromDate { get; set; }

            [Required(ErrorMessage = "To Date is required")]
            [DataType(DataType.Date)]
            public DateTime ToDate { get; set; }

            [Required(ErrorMessage = "Reason is required")]
            [StringLength(500)]
            public string Reason { get; set; }
    }
}

