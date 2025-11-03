namespace GOTG_ST10361648.Models
{
    public class Project
    {
        public int ProjectID { get; set; }

        public string ProjectName { get; set; } = string.Empty;

        public string? Location { get; set; }

        public DateTime? StartDate { get; set; }

        // Status must be 'Planned', 'Active', or 'Completed'
        public string Status { get; set; } = "Planned";
    }
}
