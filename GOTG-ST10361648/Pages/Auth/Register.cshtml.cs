using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using GOTG_ST10361648.Data;

namespace GOTG_ST10361648.Pages.Auth;
public class RegisterModel : PageModel
{
    private readonly IConfiguration _configuration;

    public RegisterModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty] public string Name { get; set; }
    [BindProperty] public string Email { get; set; }
    [BindProperty] public string Password { get; set; }
    [BindProperty] public string Role { get; set; }
    [BindProperty] public string Skills { get; set; }
    [BindProperty] public string Availability { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        string connectionString = _configuration.GetConnectionString("DefaultConnection");

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string insertUser = "INSERT INTO Users (Name, Email, PasswordHash, Role) OUTPUT INSERTED.UserID VALUES (@Name, @Email, @Password, @Role)";
            SqlCommand cmd = new SqlCommand(insertUser, conn);
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@Role", Role);

            int userId = (int)cmd.ExecuteScalar();

            if (Role == "Volunteer")
            {
                string insertVolunteer = "INSERT INTO Volunteers (UserID, Skills, Availability) VALUES (@UserID, @Skills, @Availability)";
                SqlCommand vCmd = new SqlCommand(insertVolunteer, conn);
                vCmd.Parameters.AddWithValue("@UserID", userId);
                vCmd.Parameters.AddWithValue("@Skills", Skills ?? "");
                vCmd.Parameters.AddWithValue("@Availability", Availability ?? "");
                vCmd.ExecuteNonQuery();
            }
        }

        return RedirectToPage("/Dashboards/Index");
    }
}
