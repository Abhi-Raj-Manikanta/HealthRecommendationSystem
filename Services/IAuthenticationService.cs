using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;

namespace HealthRecommendationProject.Services
{
    public interface IAuthenticationService
    {
        Task<(bool Success, string Message, int UserId)> RegisterUserAsync(RegisterViewModel model, string ipAddress);
        
        Task<(bool Success, string Message, User? User)> LoginUserAsync(LoginViewModel model, string ipAddress);
        
        Task<bool> EmailExistsAsync(string email);
        
        Task<User?> GetUserByIdAsync(int userId);
        
        Task<User?> GetUserByEmailAsync(string email);
        
        Task UpdateLastLoginAsync(int userId);
    }
}
