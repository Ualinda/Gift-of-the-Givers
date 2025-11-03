namespace GOTG_ST10361648.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    
        public class Donation
        {
            [Key]
            public int DonationID { get; set; }

            [Required]
            public int UserID { get; set; }

            [Required]
            public int ProjectID { get; set; }

            [Column(TypeName = "decimal(10,2)")]
            public decimal? Amount { get; set; }  // Cash donation

            public string? Item { get; set; }    // Non-monetary donation

            [DataType(DataType.Date)]
            public DateTime Date { get; set; } = DateTime.Now;

            // Navigation properties
            public virtual User User { get; set; }
            public virtual Project Project { get; set; }
        }
    

}
