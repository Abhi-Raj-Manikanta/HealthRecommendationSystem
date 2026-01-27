using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;

namespace HealthRecommendationProject.Services
{
    public interface IDiabetesRiskService
    {
        Task<(bool Success, string Message, HealthRecommendation? Recommendation)> AssessRiskAsync(
            int userId, DiabetesAssessmentViewModel model, UserProfile profile);
        
        Task<DiabetesAssessment?> GetLatestAssessmentAsync(int userId);
    }
}
