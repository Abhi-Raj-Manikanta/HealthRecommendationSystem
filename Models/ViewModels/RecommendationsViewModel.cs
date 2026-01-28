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

        // Latest individual assessments for the current user
        public HealthRecommendation? LatestDiabetesRisk { get; set; }
        public HealthRecommendation? LatestCardioRisk { get; set; }
        public HealthRecommendation? LatestObesityRisk { get; set; }
    }
}
