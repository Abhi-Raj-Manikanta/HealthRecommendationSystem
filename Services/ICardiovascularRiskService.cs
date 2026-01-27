using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;

namespace HealthRecommendationProject.Services
{
    public interface ICardiovascularRiskService
    {
        Task<(bool Success, string Message, HealthRecommendation? Recommendation)> AssessRiskAsync(
            int userId, CardiovascularAssessmentViewModel model, UserProfile profile);
        
        Task<CardiovascularAssessment?> GetLatestAssessmentAsync(int userId);
    }
}
