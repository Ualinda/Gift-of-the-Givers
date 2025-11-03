using Microsoft.EntityFrameworkCore;
using GOTG_ST10361648.Models;
namespace GOTG_ST10361648.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<IncidentReport> Incidents { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }
        public DbSet<VolunteerAssignment> VolunteerAssignments { get; set; }
    }

}
