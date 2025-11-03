using GOTG_ST10361648.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace GOTG_ST10361648.Pages.Incidents
{
    public class CreateModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public CreateModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public IncidentReport Incident { get; set; } = new IncidentReport();

        public void OnGet()
        {
            // You can prefill UserID here if logged-in user
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Get logged-in user's ID from session
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
            {
                // user not logged in
                TempData["ErrorMessage"] = "You must be logged in to report an incident.";
                return RedirectToPage("/Auth/Login");
            }

            Incident.UserID = userId.Value;

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO IncidentReports (UserID, Title, Description, Location)
                       VALUES (@UserID, @Title, @Description, @Location)";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", Incident.UserID);
                    command.Parameters.AddWithValue("@Title", Incident.Title);
                    command.Parameters.AddWithValue("@Description", Incident.Description);
                    command.Parameters.AddWithValue("@Location", Incident.Location);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }

            TempData["SuccessMessage"] = "Incident reported successfully!";
            return RedirectToPage("/Index");
        }

    }
}
