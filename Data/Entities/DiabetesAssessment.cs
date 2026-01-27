using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthRecommendationProject.Data.Entities
{
    [Table("DiabetesAssessment", Schema = "HRS")]
    public class DiabetesAssessment
    {
        [Key]
        public int AssessmentId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public bool FamilyHistory { get; set; }

        [Required]
        [MaxLength(50)]
        public string PhysicalActivityLevel { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string DietQuality { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal? FastingGlucose { get; set; }

        [Column(TypeName = "decimal(4,2)")]
        public decimal? HbA1c { get; set; }

        [Required]
        public bool FrequentUrination { get; set; }

        [Required]
        public bool ExcessiveThirst { get; set; }

        [Required]
        public bool UnexplainedWeightLoss { get; set; }

        [Required]
        public bool Fatigue { get; set; }

        public DateTime AssessmentDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}
