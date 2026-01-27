namespace HealthRecommendationProject.Models.ViewModels
{
    public class RiskAnalyticsViewModel
    {
        public Dictionary<string, int> DiabetesRiskDistribution { get; set; } = new();
        public Dictionary<string, int> CardiovascularRiskDistribution { get; set; } = new();
        public Dictionary<string, int> ObesityRiskDistribution { get; set; } = new();
    }
}
