using GOTG_ST10361648.Models;

namespace GOTG_ST10361648.Models
{
    public class Volunteer1
    {
        public int VolunteerID { get; set; }
        public int UserID { get; set; }
        public string? Skills { get; set; }
        public string? Availability { get; set; }

        // Navigation
        public User User { get; set; } = null!;
        public ICollection<VolunteerAssignment>? Assignments { get; set; }
    }
}
