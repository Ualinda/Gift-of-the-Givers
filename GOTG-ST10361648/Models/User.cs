namespace GOTG_ST10361648.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; 
        public string Role { get; set; } = "User"; // Default role
        // Navigation property to Volunteer
        public Volunteer? VolunteerProfile { get; set; }
    }

    public class Volunteer
    {
        public int VolunteerID { get; set; }
        public int UserID { get; set; }
        public string? Skills { get; set; }
        public string? Availability { get; set; }

        // Navigation property back to User
        public User? User { get; set; }
    }
}

