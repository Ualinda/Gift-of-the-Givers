using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace GOTG_ST10361648.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IConfiguration _config;
        private readonly string _connStr;

        public LoginModel(IConfiguration config)
        {
            _config = config;
            _connStr = _config.GetConnectionString("DefaultConnection");
        }

        [BindProperty] public string Email { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand(
                "SELECT UserID, Role FROM Users WHERE Email=@Email AND PasswordHash=@Password", conn);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Password", Password);

            var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                ErrorMessage = "Invalid email or password.";
                return Page();
            }

            var userId = reader.GetInt32(0);
            var role = reader.GetString(1);

            // ✅ Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, Email),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // ✅ Sign in
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // ✅ Optional: store in session
            HttpContext.Session.SetInt32("UserID", userId);

            return RedirectToPage("/Dashboards/Index");
        }
    }
}
