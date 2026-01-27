using HealthRecommendationProject.Data;
using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Helpers;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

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
                // Check if email already exists
                if (await EmailExistsAsync(model.Email))
                {
                    return (false, "An account with this email already exists.", 0);
                }

                // Generate salt and hash password
                string salt = SecurityHelper.GenerateSalt();
                string passwordHash = SecurityHelper.HashPassword(model.Password, salt);

                // Create new user
                var user = new User
                {
                    Email = model.Email,
                    PasswordHash = passwordHash,
                    Salt = salt,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Log registration
                await _auditService.LogActionAsync(
                    userId: user.UserId,
                    action: "REGISTER",
                    tableName: "Users",
                    recordId: user.UserId,
                    newValues: $"Email: {user.Email}",
                    ipAddress: ipAddress
                );

                return (true, "Registration successful!", user.UserId);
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
                var user = await GetUserByEmailAsync(model.Email);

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
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.LastLoginDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }
    }
}
