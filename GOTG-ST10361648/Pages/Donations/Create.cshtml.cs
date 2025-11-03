using GOTG_ST10361648;
using GOTG_ST10361648.Data;
using GOTG_ST10361648.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GOTG_ST10361648.Data;
using GOTG_ST10361648.Models;

namespace GOTG_ST10361648.Pages.Donations
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Donation Donation { get; set; } = new Donation();

        public List<Project> Projects { get; set; } = new List<Project>();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            // Load projects for dropdown
            Projects = await _context.Projects
                        .Where(p => p.Status != "Completed")
                        .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fill in all required fields correctly.";
                Projects = await _context.Projects
                            .Where(p => p.Status != "Completed")
                            .ToListAsync();
                return Page();
            }

            // Attach current logged-in user
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
            {
                ErrorMessage = "You must be logged in to donate.";
                return Page();
            }

            Donation.UserID = userId.Value;
            Donation.Date = DateTime.Now;

            try
            {
                _context.Donations.Add(Donation);
                await _context.SaveChangesAsync();

                SuccessMessage = "Donation submitted successfully!";
                return RedirectToPage("/Donations/List");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error saving donation: {ex.Message}";
                return Page();
            }
        }
    }
}
