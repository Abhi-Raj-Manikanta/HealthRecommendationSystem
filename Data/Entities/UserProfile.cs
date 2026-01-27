using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthRecommendationProject.Data.Entities
{
    [Table("UserProfiles", Schema = "HRS")]
    public class UserProfile
    {
        [Key]
        public int ProfileId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [MaxLength(20)]
        public string Gender { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Height { get; set; } // in cm

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Weight { get; set; } // in kg

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        // Calculated property
        [NotMapped]
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        [NotMapped]
        public decimal? BMI
        {
            get
            {
                if (Height.HasValue && Weight.HasValue && Height.Value > 0)
                {
                    var heightInMeters = Height.Value / 100;
                    return Math.Round(Weight.Value / (heightInMeters * heightInMeters), 2);
                }
                return null;
            }
        }
    }
}
