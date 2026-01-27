using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthRecommendationProject.Data.Entities
{
    [Table("Users", Schema = "HRS")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Salt { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? LastLoginDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual UserProfile? UserProfile { get; set; }
        public virtual ICollection<DiabetesAssessment> DiabetesAssessments { get; set; } = new List<DiabetesAssessment>();
        public virtual ICollection<CardiovascularAssessment> CardiovascularAssessments { get; set; } = new List<CardiovascularAssessment>();
        public virtual ICollection<ObesityAssessment> ObesityAssessments { get; set; } = new List<ObesityAssessment>();
        public virtual ICollection<HealthRecommendation> HealthRecommendations { get; set; } = new List<HealthRecommendation>();
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }
}
