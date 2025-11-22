using LeaveManage.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LeaveManage.Controllers
{
    public class AccountController : Controller
    {
        private readonly string connectionString = "Server=HP\\SQLEXPRESS01;Database=LEAVEMANAGEMENT;Trusted_Connection=True;Encrypt=False;";
        private  static string name;
        private static int Id;
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
             
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", model.Email);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            TempData["SuccessMessage"] = "You have already registered wait for the Mail";
                            return RedirectToAction("Index", "Home");
                        }
                    }

                    string query = "INSERT INTO Users (Name, Email, Phone) VALUES (@Name, @Email, @Phone)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", model.Name);
                        cmd.Parameters.AddWithValue("@Email", model.Email);
                        cmd.Parameters.AddWithValue("@Phone", model.Phone);
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["SuccessMessage"] = "You have registered successfully! An email will be sent once admin approves or denies your request.";
                return View(model);
            }
            return View(model);
        }

        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(SignUpModel model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT COUNT(*) FROM Employees WHERE EmployeeId = @EmployeeId AND Name = @Name";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeId", model.EmployeeId);
                        cmd.Parameters.AddWithValue("@Name", model.Name);

                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            name = model.Name;
                            Id = model.EmployeeId;
                            TempData["SuccessMessage"] = "Welcome back! You have signed in successfully.";
                            if (model.EmployeeId == 1001)
                            {
                                return RedirectToAction("Index", "Admin");
                            }
                            else
                            {
                                return RedirectToAction("Apply", "Account"); 
                            }
                            
                        }
                        else
                        {
                            TempData["UnSuccessMessage"] = "Invalid Name or Employee Id";
                            return RedirectToAction("SignUp", "Account");
                        }
                    }
                }
            }
            return View(model);
        }


        [HttpGet]
        public IActionResult Apply()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Apply(LeaveRequestModel model)
        {
            if (ModelState.IsValid)
            {
               
                if (model.ToDate < model.FromDate)
                {
                    TempData["ErrorMessage"] = "To Date cannot be earlier than From Date.";
                    return View(model);
                }

                int requestedDays = (model.ToDate - model.FromDate).Days + 1; 

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    
                    string empQuery = "SELECT Name, Gmail, CasualLeave, MedicalLeave, ParentalLeave FROM Employees WHERE EmployeeId = @EmployeeId";
                    string empName = "";
                    string empEmail = "";
                    int casualLeave = 0, medicalLeave = 0, parentalLeave = 0;

                    using (SqlCommand empCmd = new SqlCommand(empQuery, conn))
                    {
                        empCmd.Parameters.AddWithValue("@EmployeeId", Id);

                        using (SqlDataReader reader = empCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                empName = reader["Name"].ToString();
                                empEmail = reader["Gmail"].ToString();
                                casualLeave = Convert.ToInt32(reader["CasualLeave"]);
                                medicalLeave = Convert.ToInt32(reader["MedicalLeave"]);
                                parentalLeave = Convert.ToInt32(reader["ParentalLeave"]);
                            }
                            else
                            {
                                TempData["ErrorMessage"] = "Employee not found.";
                                return View(model);
                            }
                        }
                    }

                    bool hasEnoughLeave = false;
                    switch (model.LeaveType)
                    {
                        case "CasualLeave":
                            hasEnoughLeave = requestedDays <= casualLeave;
                            break;
                        case "MedicalLeave":
                            hasEnoughLeave = requestedDays <= medicalLeave;
                            break;
                        case "ParentalLeave":
                            hasEnoughLeave = requestedDays <= parentalLeave;
                            break;
                    }

                    if (!hasEnoughLeave)
                    {
                        TempData["ErrorMessage"] = $"Not enough {model.LeaveType}. Requested {requestedDays}, available: {(model.LeaveType == "CasualLeave" ? casualLeave : model.LeaveType == "MedicalLeave" ? medicalLeave : parentalLeave)}";
                        return View(model);
                    }

                    string query = @"INSERT INTO LeaveRequests 
                            (Name, EmployeeId, LeaveType, FromDate, ToDate, Reason, Email, Status) 
                            VALUES (@Name, @EmployeeId, @LeaveType, @FromDate, @ToDate, @Reason, @Email, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", empName);
                        cmd.Parameters.AddWithValue("@EmployeeId", Id);
                        cmd.Parameters.AddWithValue("@LeaveType", model.LeaveType);
                        cmd.Parameters.AddWithValue("@FromDate", model.FromDate);
                        cmd.Parameters.AddWithValue("@ToDate", model.ToDate);
                        cmd.Parameters.AddWithValue("@Reason", model.Reason);
                        cmd.Parameters.AddWithValue("@Email", empEmail);
                        cmd.Parameters.AddWithValue("@Status", 0); 

                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }

                TempData["SuccessMessage"] = "Leave request submitted successfully!";
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }
        public IActionResult IndexAdmin()
        {
            return View();
        }

        
       
    }
}
