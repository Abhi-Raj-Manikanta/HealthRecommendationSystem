using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthRecommendationProject.Data.Entities
{
    [Table("ObesityAssessment", Schema = "HRS")]
    public class ObesityAssessment
    {
        [Key]
        public int AssessmentId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? BMI { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? WaistCircumference { get; set; }

        [Required]
        [MaxLength(50)]
        public string PhysicalActivityLevel { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string DietaryHabits { get; set; } = string.Empty;

        [Required]
        public int MealsPerDay { get; set; }

        [Required]
        [MaxLength(50)]
        public string SnackingFrequency { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string WaterIntake { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(3,1)")]
        public decimal SleepHours { get; set; }

        [Required]
        [MaxLength(50)]
        public string StressLevel { get; set; } = string.Empty;

        [Required]
        public bool EmotionalEating { get; set; }

        public DateTime AssessmentDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}
