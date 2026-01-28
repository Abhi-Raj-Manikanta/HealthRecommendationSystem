using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthRecommendationProject.Data.Entities
{
    [Table("HealthRecommendations", Schema = "HRS")]
    public class HealthRecommendation
    {
        [Key]
        public int RecommendationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string DiseaseType { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string RiskLevel { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal? RiskScore { get; set; }

        [Required]
        public string RecommendationText { get; set; } = string.Empty;

        public string? LifestyleChanges { get; set; }

        public string? DietaryRecommendations { get; set; }

        public string? ExerciseRecommendations { get; set; }

        public string? MedicalAdvice { get; set; }

        public int? AssessmentId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}
