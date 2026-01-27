using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;

namespace HealthRecommendationProject.Services
{
    public interface IObesityRiskService
    {
        Task<(bool Success, string Message, HealthRecommendation? Recommendation)> AssessRiskAsync(
            int userId, ObesityAssessmentViewModel model, UserProfile profile);
        
        Task<ObesityAssessment?> GetLatestAssessmentAsync(int userId);
    }
}
