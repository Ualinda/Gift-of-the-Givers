

namespace GOTG_ST10361648.Models
{
    public class VolunteerAssignment
    {
        public int VolunteerAssignmentID { get; set; }

        public int VolunteerID { get; set; }
        public Volunteer Volunteer { get; set; } = null!;

        public int TaskEntityID { get; set; }
        public TaskEntity Task { get; set; } = null!;

        public string Status { get; set; } = "Assigned"; // Assigned, Completed, etc.
    }
}
