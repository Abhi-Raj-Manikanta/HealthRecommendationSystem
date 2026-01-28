using HealthRecommendationProject.Data;
using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Helpers;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HealthRecommendationProject.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public AuthenticationService(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<(bool Success, string Message, int UserId)> RegisterUserAsync(RegisterViewModel model, string ipAddress)
        {
            try
            {
                string trimmedEmail = model.Email.Trim();
                // Check if email already exists
                if (await EmailExistsAsync(trimmedEmail))
                {
                    return (false, "An account with this email already exists.", 0);
                }

                // Generate salt and hash password
                string salt = SecurityHelper.GenerateSalt();
                string passwordHash = SecurityHelper.HashPassword(model.Password, salt);

                // Create new user via SP
                var userIdResult = await _context.Database.SqlQueryRaw<int>(
                    "EXEC HRS.sp_RegisterUser @Email, @PasswordHash, @Salt",
                    new SqlParameter("@Email", trimmedEmail),
                    new SqlParameter("@PasswordHash", passwordHash),
                    new SqlParameter("@Salt", salt)
                ).ToListAsync();

                int userId = userIdResult.FirstOrDefault();

                // Log registration
                await _auditService.LogActionAsync(
                    userId: userId,
                    action: "REGISTER",
                    tableName: "Users",
                    recordId: userId,
                    newValues: $"Email: {model.Email}",
                    ipAddress: ipAddress
                );

                return (true, "Registration successful!", userId);
            }
            catch (Exception ex)
            {
                return (false, $"Registration failed: {ex.Message}", 0);
            }
        }

        public async Task<(bool Success, string Message, User? User)> LoginUserAsync(LoginViewModel model, string ipAddress)
        {
            try
            {
                string trimmedEmail = model.Email.Trim();
                var user = await GetUserByEmailAsync(trimmedEmail);

                if (user == null)
                {
                    await _auditService.LogActionAsync(
                        userId: null,
                        action: "LOGIN_FAILED",
                        tableName: "Users",
                        newValues: $"Email: {model.Email} - User not found",
                        ipAddress: ipAddress
                    );
                    return (false, "Invalid email or password.", null);
                }

                if (!user.IsActive)
                {
                    await _auditService.LogActionAsync(
                        userId: user.UserId,
                        action: "LOGIN_FAILED",
                        tableName: "Users",
                        newValues: "Account is inactive",
                        ipAddress: ipAddress
                    );
                    return (false, "Your account has been deactivated.", null);
                }

                // Verify password
                if (!SecurityHelper.VerifyPassword(model.Password, user.PasswordHash, user.Salt))
                {
                    await _auditService.LogActionAsync(
                        userId: user.UserId,
                        action: "LOGIN_FAILED",
                        tableName: "Users",
                        newValues: "Invalid password",
                        ipAddress: ipAddress
                    );
                    return (false, "Invalid email or password.", null);
                }

                // Update last login
                await UpdateLastLoginAsync(user.UserId);

                // Log successful login
                await _auditService.LogActionAsync(
                    userId: user.UserId,
                    action: "LOGIN",
                    tableName: "Users",
                    recordId: user.UserId,
                    ipAddress: ipAddress
                );

                return (true, "Login successful!", user);
            }
            catch (Exception ex)
            {
                return (false, $"Login failed: {ex.Message}", null);
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.UserProfile)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.UserProfile)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task UpdateLastLoginAsync(int userId)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC HRS.sp_UpdateLastLogin @UserId",
                new SqlParameter("@UserId", userId)
            );
        }
    }
}
