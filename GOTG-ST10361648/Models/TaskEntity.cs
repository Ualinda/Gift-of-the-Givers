using GOTG_ST10361648.Models;
namespace GOTG_ST10361648
{
    public class TaskEntity
    {
        public int TaskEntityID { get; set; }
        public string TaskDescription { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }

        public int ProjectID { get; set; }
        public Project Project { get; set; } = null!;

        public ICollection<VolunteerAssignment>? Assignments { get; set; }
    }
}
