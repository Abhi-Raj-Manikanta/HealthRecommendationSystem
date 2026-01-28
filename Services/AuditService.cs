using HealthRecommendationProject.Data;
using HealthRecommendationProject.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HealthRecommendationProject.Services
{
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogActionAsync(int? userId, string action, string? tableName = null, 
            int? recordId = null, string? oldValues = null, string? newValues = null, 
            string? ipAddress = null, string? userAgent = null)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC HRS.sp_InsertAuditLog @UserId, @Action, @TableName, @RecordId, @OldValues, @NewValues, @IPAddress, @UserAgent",
                new SqlParameter("@UserId", (object?)userId ?? DBNull.Value),
                new SqlParameter("@Action", action),
                new SqlParameter("@TableName", (object?)tableName ?? DBNull.Value),
                new SqlParameter("@RecordId", (object?)recordId ?? DBNull.Value),
                new SqlParameter("@OldValues", (object?)oldValues ?? DBNull.Value),
                new SqlParameter("@NewValues", (object?)newValues ?? DBNull.Value),
                new SqlParameter("@IPAddress", (object?)ipAddress ?? DBNull.Value),
                new SqlParameter("@UserAgent", (object?)userAgent ?? DBNull.Value)
            );
        }

        public async Task<List<AuditLog>> GetUserAuditLogsAsync(int userId, int count = 50)
        {
            return await _context.AuditLogs
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Timestamp)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<AuditLog>> GetTableAuditLogsAsync(string tableName, int count = 50)
        {
            return await _context.AuditLogs
                .Where(a => a.TableName == tableName)
                .OrderByDescending(a => a.Timestamp)
                .Take(count)
                .ToListAsync();
        }
    }
}
