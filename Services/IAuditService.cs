using HealthRecommendationProject.Data.Entities;

namespace HealthRecommendationProject.Services
{
    public interface IAuditService
    {
        Task LogActionAsync(int? userId, string action, string? tableName = null, int? recordId = null, 
            string? oldValues = null, string? newValues = null, string? ipAddress = null, string? userAgent = null);
        
        Task<List<AuditLog>> GetUserAuditLogsAsync(int userId, int count = 50);
        
        Task<List<AuditLog>> GetTableAuditLogsAsync(string tableName, int count = 50);
    }
}
