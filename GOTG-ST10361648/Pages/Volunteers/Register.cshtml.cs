using GOTG_ST10361648.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace GOTG_ST10361648.Pages.Volunteers
{
    public class Register : PageModel
    {
        private readonly IConfiguration _configuration;

        public Register(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public User User { get; set; } = new User();

        [BindProperty]
        public Volunteer Volunteer { get; set; } = new Volunteer();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            // Hash the password
            string passwordHash = HashPassword(User.PasswordHash);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // 1️⃣ Insert into Users table
                string insertUserSql = @"INSERT INTO Users (Name, Email, PasswordHash, Role)
                                         VALUES (@Name, @Email, @PasswordHash, @Role);
                                         SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(insertUserSql, connection))
                {
                    cmd.Parameters.AddWithValue("@Name", User.Name);
                    cmd.Parameters.AddWithValue("@Email", User.Email);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    cmd.Parameters.AddWithValue("@Role", "Volunteer");

                    int newUserId = Convert.ToInt32(cmd.ExecuteScalar());
                    Volunteer.UserID = newUserId;
                }

                // 2️⃣ Insert into Volunteers table
                string insertVolunteerSql = @"INSERT INTO Volunteers (UserID, Skills, Availability)
                                              VALUES (@UserID, @Skills, @Availability)";

                using (SqlCommand cmd = new SqlCommand(insertVolunteerSql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserID", Volunteer.UserID);
                    cmd.Parameters.AddWithValue("@Skills", Volunteer.Skills ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Availability", Volunteer.Availability ?? string.Empty);

                    cmd.ExecuteNonQuery();
                }
            }

            TempData["SuccessMessage"] = "Volunteer registered successfully!";
            return RedirectToPage("/Index");
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
