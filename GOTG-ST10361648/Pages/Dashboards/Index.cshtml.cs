using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace GOTG_ST10361648.Pages.Dashboards
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _config;
        private readonly string _connStr;

        public IndexModel(IConfiguration config)
        {
            _config = config;
            _connStr = _config.GetConnectionString("DefaultConnection");
        }

        [BindProperty]
        public InputModel Profile { get; set; } = new();

        public string? Message { get; set; }

        public List<VolunteerTaskDto> MyTasks { get; set; } = new();

        public List<AdminUserDto> AllUsers { get; set; } = new();
        public List<AdminProjectDto> AllProjects { get; set; } = new();
        public List<DonationDto> AllDonations { get; set; } = new();
        public List<IncidentDto> AllIncidents { get; set; } = new();

        // ----------------- GET -----------------
        public void OnGet()
        {
            LoadProfile();
            LoadTasks();

            if (User.IsInRole("Admin"))
            {
                LoadAllUsers();
                LoadAllProjects();
                LoadAllDonations();
                LoadAllIncidents();
            }
        }

        // ----------------- PROFILE -----------------
        public IActionResult OnPostUpdateProfile()
        {
            if (!ModelState.IsValid)
            {
                LoadProfile();
                LoadTasks();
                return Page();
            }

            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToPage("/Auth/Login");

            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand(@"
                UPDATE Users
                SET Name=@name, Email=@em,
                    PasswordHash=CASE WHEN @pw IS NOT NULL AND @pw<>'' THEN @pw ELSE PasswordHash END
                WHERE UserID=@id", conn);

            cmd.Parameters.AddWithValue("@name", Profile.Name);
            cmd.Parameters.AddWithValue("@em", Profile.Email);
            cmd.Parameters.AddWithValue("@pw", (object?)Profile.Password ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", userId.Value);

            cmd.ExecuteNonQuery();

            Message = "Profile updated successfully.";
            LoadProfile();
            LoadTasks();
            return Page();
        }

        private void LoadProfile()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return;

            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand("SELECT Name, Email, Role FROM Users WHERE UserID=@id", conn);
            cmd.Parameters.AddWithValue("@id", userId.Value);

            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                Profile.Name = rdr["Name"].ToString()!;
                Profile.Email = rdr["Email"].ToString()!;
                Profile.Role = rdr["Role"].ToString()!;
            }
        }

        // ----------------- INCIDENT -----------------
        public IActionResult OnPostReportIncident(string Title, string Description, string Location)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToPage("/Auth/Login");

            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand(@"
                INSERT INTO IncidentReports (UserID, Title, Description, Location, DateReported)
                VALUES (@uid, @title, @desc, @loc, @date)", conn);

            cmd.Parameters.AddWithValue("@uid", userId.Value);
            cmd.Parameters.AddWithValue("@title", Title);
            cmd.Parameters.AddWithValue("@desc", Description);
            cmd.Parameters.AddWithValue("@loc", Location);
            cmd.Parameters.AddWithValue("@date", DateTime.UtcNow);

            cmd.ExecuteNonQuery();

            Message = "Incident reported successfully!";
            return RedirectToPage();
        }

        // ----------------- TASKS -----------------
        private void LoadTasks()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return;

            // Only for volunteers
            if (!User.IsInRole("Volunteer")) return;

            // Get VolunteerID
            int? volunteerId = null;
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT VolunteerID FROM Volunteers WHERE UserID=@uid", conn);
                cmd.Parameters.AddWithValue("@uid", userId.Value);
                volunteerId = cmd.ExecuteScalar() as int?;
            }
            if (volunteerId == null) return;

            using var conn2 = new SqlConnection(_connStr);
            conn2.Open();
            var cmd2 = new SqlCommand(@"
                SELECT pt.TaskID, pt.TaskDescription, pt.DueDate, va.Status
                FROM ProjectTasks pt
                LEFT JOIN VolunteerAssignments va ON pt.TaskID = va.TaskID
                WHERE va.VolunteerID=@vid", conn2);
            cmd2.Parameters.AddWithValue("@vid", volunteerId.Value);

            using var rdr = cmd2.ExecuteReader();
            while (rdr.Read())
            {
                MyTasks.Add(new VolunteerTaskDto
                {
                    TaskID = (int)rdr["TaskID"],
                    TaskName = rdr["TaskDescription"].ToString()!,
                    Description = rdr["TaskDescription"].ToString()!,
                    DateDue = rdr["DueDate"] as DateTime?,
                    Status = rdr["Status"]?.ToString() ?? "Assigned"
                });
            }
        }

        // ----------------- ADMIN DATA -----------------
        private void LoadAllUsers()
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand("SELECT UserID, Name, Email, Role FROM Users", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                AllUsers.Add(new AdminUserDto
                {
                    UserID = (int)rdr["UserID"],
                    Name = rdr["Name"].ToString()!,
                    Email = rdr["Email"].ToString()!,
                    Role = rdr["Role"].ToString()!
                });
            }
        }

        private void LoadAllProjects()
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand("SELECT ProjectID, ProjectName, Location, Status FROM Projects", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                AllProjects.Add(new AdminProjectDto
                {
                    ProjectID = (int)rdr["ProjectID"],
                    ProjectName = rdr["ProjectName"].ToString()!,
                    Location = rdr["Location"].ToString(),
                    Status = rdr["Status"].ToString()!
                });
            }
        }

        private void LoadAllDonations()
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand("SELECT DonationID, UserID, ProjectID, Amount, Item FROM Donations", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                AllDonations.Add(new DonationDto
                {
                    DonationID = (int)rdr["DonationID"],
                    UserID = (int)rdr["UserID"],
                    ProjectID = (int)rdr["ProjectID"],
                    Amount = rdr["Amount"] as decimal?,
                    Item = rdr["Item"].ToString()
                });
            }
        }

        private void LoadAllIncidents()
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand("SELECT ReportID, UserID, Title, Description, Location, Status, DateReported FROM IncidentReports", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                AllIncidents.Add(new IncidentDto
                {
                    ReportID = (int)rdr["ReportID"],
                    UserID = (int)rdr["UserID"],
                    Title = rdr["Title"].ToString()!,
                    Description = rdr["Description"].ToString()!,
                    Location = rdr["Location"].ToString()!,
                    Status = rdr["Status"].ToString()!,
                    DateReported = (DateTime)rdr["DateReported"]
                });
            }
        }

        // ----------------- HELPERS -----------------
        private int? GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return claim != null ? int.Parse(claim) : (int?)null;
        }

        // ----------------- DTOs -----------------
        public class InputModel
        {
            [Required] public string Name { get; set; } = "";
            [Required, EmailAddress] public string Email { get; set; } = "";
            [DataType(DataType.Password)] public string? Password { get; set; }
            public string? Role { get; set; }
        }

        public class VolunteerTaskDto
        {
            public int TaskID { get; set; }
            public string TaskName { get; set; } = "";
            public string Description { get; set; } = "";
            public DateTime? DateDue { get; set; }
            public string Status { get; set; } = "";
        }

        public class AdminUserDto
        {
            public int UserID { get; set; }
            public string Name { get; set; } = "";
            public string Email { get; set; } = "";
            public string Role { get; set; } = "";
        }

        public class AdminProjectDto
        {
            public int ProjectID { get; set; }
            public string ProjectName { get; set; } = "";
            public string? Location { get; set; }
            public string Status { get; set; } = "";
        }

        public class DonationDto
        {
            public int DonationID { get; set; }
            public int UserID { get; set; }
            public int ProjectID { get; set; }
            public decimal? Amount { get; set; }
            public string? Item { get; set; }
        }

        public class IncidentDto
        {
            public int ReportID { get; set; }
            public int UserID { get; set; }
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public string Location { get; set; } = "";
            public string Status { get; set; } = "";
            public DateTime DateReported { get; set; }
        }
    }
}
