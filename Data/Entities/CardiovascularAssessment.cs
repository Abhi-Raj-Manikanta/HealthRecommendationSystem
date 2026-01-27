using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthRecommendationProject.Data.Entities
{
    [Table("CardiovascularAssessment", Schema = "HRS")]
    public class CardiovascularAssessment
    {
        [Key]
        public int AssessmentId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string SmokingStatus { get; set; } = string.Empty;

        public int? BloodPressureSystolic { get; set; }

        public int? BloodPressureDiastolic { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? CholesterolTotal { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? CholesterolHDL { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? CholesterolLDL { get; set; }

        [Required]
        public bool FamilyHistory { get; set; }

        [Required]
        [MaxLength(50)]
        public string ExerciseFrequency { get; set; } = string.Empty;

        [Required]
        public bool ChestPain { get; set; }

        [Required]
        public bool Shortness { get; set; }

        [Required]
        [MaxLength(50)]
        public string StressLevel { get; set; } = string.Empty;

        public DateTime AssessmentDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}
