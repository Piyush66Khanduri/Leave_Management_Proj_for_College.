using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LeaveManage.Controllers
{
    public class AdminController : Controller
    {
        private readonly string connectionString = "Server=HP\\SQLEXPRESS01;Database=LEAVEMANAGEMENT;Trusted_Connection=True;Encrypt=False;";
        public IActionResult Index()
        {
            return View();
        }
        private void SendEmail(string toEmail, string subject, string body)
        {
            using (var client = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587))
            {
                client.EnableSsl = true;
                client.Credentials = new System.Net.NetworkCredential(
                    "mansinner666@gmail.com", "jfuaihaslyggigsl"
                );

                var mailMessage = new System.Net.Mail.MailMessage();
                mailMessage.From = new System.Net.Mail.MailAddress("mansinner666@gmail.com");
                mailMessage.To.Add(toEmail);
                mailMessage.Subject = subject;
                mailMessage.Body = body;

                client.Send(mailMessage);
            }
        }
        public IActionResult LeaveManagement()
        {
           
            var leaveRequests = new List<dynamic>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT RequestId, Name, EmployeeId, LeaveType, FromDate, ToDate, Reason, Email, Status FROM LeaveRequests WHERE Status = 0";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            leaveRequests.Add(new
                            {
                                RequestId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                EmployeeId = reader.GetInt32(2),
                                LeaveType = reader.GetString(3),
                                FromDate = reader.GetDateTime(4).ToString("yyyy-MM-dd"),
                                ToDate = reader.GetDateTime(5).ToString("yyyy-MM-dd"),
                                Reason = reader.GetString(6),
                                Email = reader.GetString(7),
                                Status = reader.GetInt32(8)
                            });
                        }
                    }
                }
            }

            return View(leaveRequests);
        }

       
        [HttpPost]
        public IActionResult ApproveLeave(int requestId, string fromDate, string toDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

             
                string selectQuery = "SELECT EmployeeId, LeaveType, FromDate, ToDate, Name, Email FROM LeaveRequests WHERE RequestId = @RequestId";
                int employeeId = 0;
                string leaveType = "", name = "", email = "";
                DateTime requestedFrom = DateTime.Now, requestedTo = DateTime.Now;
                using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestId", requestId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            employeeId = reader.GetInt32(0);
                            leaveType = reader.GetString(1);
                            requestedFrom = reader.GetDateTime(2);
                            requestedTo = reader.GetDateTime(3);
                            name = reader.GetString(4);
                            email = reader.GetString(5);
                        }
                    }
                }

               
                DateTime adminFrom = DateTime.Parse(fromDate);
                DateTime adminTo = DateTime.Parse(toDate);
                int totalDays = (adminTo - adminFrom).Days + 1;

            
                string updateLeaveQuery = $"UPDATE Employees SET {leaveType} = {leaveType} - @Days WHERE EmployeeId = @EmployeeId";
                using (SqlCommand updateCmd = new SqlCommand(updateLeaveQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@Days", totalDays);
                    updateCmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    updateCmd.ExecuteNonQuery();
                }

            
                string updateRequestQuery = "UPDATE LeaveRequests SET Status = 1, FromDate = @FromDate, ToDate = @ToDate WHERE RequestId = @RequestId";
                using (SqlCommand updateCmd = new SqlCommand(updateRequestQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@FromDate", adminFrom);
                    updateCmd.Parameters.AddWithValue("@ToDate", adminTo);
                    updateCmd.Parameters.AddWithValue("@RequestId", requestId);
                    updateCmd.ExecuteNonQuery();
                }

                string subject = "Your Leave Request is Approved";
                string body = $"Hello {name},\n\nYour leave request has been approved.\nFrom: {adminFrom:yyyy-MM-dd}\nTo: {adminTo:yyyy-MM-dd}\nTotal Days: {totalDays}";
                SendEmail(email, subject, body);
            }

            return RedirectToAction("LeaveManagement");
        }

        [HttpPost]
        public IActionResult DenyLeave(int requestId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string selectQuery = "SELECT Name, Email FROM LeaveRequests WHERE RequestId = @RequestId";
                string name = "", email = "";
                using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestId", requestId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            name = reader.GetString(0);
                            email = reader.GetString(1);
                        }
                    }
                }

     
                string deleteQuery = "DELETE FROM LeaveRequests WHERE RequestId = @RequestId";
                using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@RequestId", requestId);
                    cmd.ExecuteNonQuery();
                }

     
                string subject = "Your Leave Request is Denied";
                string body = $"Hello {name},\n\nYour leave request has been denied.";
                SendEmail(email, subject, body);
            }

            return RedirectToAction("LeaveManagement");
        }


        
        public IActionResult NewEmployee()
        {
            var pendingUsers = new List<dynamic>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT UserId, Name, Email, Phone FROM Users WHERE Status = 0";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            pendingUsers.Add(new
                            {
                                UserId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Email = reader.GetString(2),
                                Phone = reader.IsDBNull(3) ? "" : reader.GetString(3)
                            });
                        }
                    }
                }
            }

            return View(pendingUsers);
        }

        
        [HttpPost]
        public IActionResult Approve(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                
                string selectQuery = "SELECT Name, Email, Phone FROM Users WHERE UserId = @UserId";
                string name = "", email = "", phone = "";
                using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@UserId", userId);
                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            name = reader.GetString(0);
                            email = reader.GetString(1);
                            phone = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        }
                    }
                }

                
                string updateQuery = "UPDATE Users SET Status = 1 WHERE UserId = @UserId";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@UserId", userId);
                    updateCmd.ExecuteNonQuery();
                }

                int employeeId = GenerateUniqueEmployeeId(conn);
                string insertQuery = @"INSERT INTO Employees (EmployeeId, Name, Gmail, PhoneNo)
                                   VALUES (@EmployeeId, @Name, @Email, @Phone)";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    insertCmd.Parameters.AddWithValue("@Name", name);
                    insertCmd.Parameters.AddWithValue("@Email", email);
                    insertCmd.Parameters.AddWithValue("@Phone", phone);
                    insertCmd.ExecuteNonQuery();
                }
                string subject = "Your Employee Request is Approved";
                string body = $"Hello {name},\n\nYour request has been approved!\nYour Employee ID is: {employeeId}";
                SendEmail(email, subject, body);
            }
            

            return RedirectToAction("NewEmployee");
        }
        private int GenerateUniqueEmployeeId(SqlConnection conn)
        {
            Random rnd = new Random();
            int empId;
            bool exists = true;

            while (exists)
            {
                empId = rnd.Next(1000, 9999); 

                string checkQuery = "SELECT COUNT(*) FROM Employees WHERE EmployeeId = @EmployeeId";
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", empId);
                    exists = (int)cmd.ExecuteScalar() > 0;
                }

                if (!exists) return empId;
            }

            return 0; 
        }

      



        [HttpPost]
        public IActionResult Deny(int userId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string email = "", name = "";
                string selectQuery = "SELECT Name, Email FROM Users WHERE UserId = @UserId";
                using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@UserId", userId);
                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            name = reader.GetString(0);
                            email = reader.GetString(1);
                        }
                    }
                }

              
                string deleteQuery = "DELETE FROM Users WHERE UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.ExecuteNonQuery();
                }

                
                string subject = "Your Employee Request is Denied";
                string body = $"Hello {name},\n\nWe are sorry, your request has been denied.";
                SendEmail(email, subject, body);
            }

            return RedirectToAction("NewEmployees");
        }


        /* public IActionResult NewEmployee()
          {
              return View();
          }*/
    }
}
