using HealthRecommendationProject.Data.Entities;

namespace HealthRecommendationProject.Models.ViewModels
{
    public class RecommendationsViewModel
    {
        public List<HealthRecommendation> Recommendations { get; set; } = new List<HealthRecommendation>();
        public string UserName { get; set; } = string.Empty;
        public bool HasDiabetesAssessment { get; set; }
        public bool HasCardiovascularAssessment { get; set; }
        public bool HasObesityAssessment { get; set; }
    }
}
