using HealthRecommendationProject.Data;
using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;
using HealthRecommendationProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HealthRecommendationProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthenticationService _authService;
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public AccountController(IAuthenticationService authService, ApplicationDbContext context, IAuditService auditService)
        {
            _authService = authService;
            _context = context;
            _auditService = auditService;
        }

        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (IsUserLoggedIn())
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var result = await _authService.RegisterUserAsync(model, ipAddress);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", result.Message);
            return View(model);
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            if (IsUserLoggedIn())
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var result = await _authService.LoginUserAsync(model, ipAddress);

            if (result.Success && result.User != null)
            {
                // Set session
                HttpContext.Session.SetInt32("UserId", result.User.UserId);
                HttpContext.Session.SetString("UserEmail", result.User.Email);

                TempData["SuccessMessage"] = "Welcome back!";

                // Check if user has a profile
                if (result.User.UserProfile == null)
                {
                    return RedirectToAction("CreateProfile");
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", result.Message);
            return View(model);
        }

        // GET: Account/Logout
        public async Task<IActionResult> Logout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            
            if (userId.HasValue)
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
                await _auditService.LogActionAsync(
                    userId: userId.Value,
                    action: "LOGOUT",
                    ipAddress: ipAddress
                );
            }

            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/CreateProfile
        [HttpGet]
        public IActionResult CreateProfile()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login");

            var userId = HttpContext.Session.GetInt32("UserId");
            var existingProfile = _context.UserProfiles.FirstOrDefault(p => p.UserId == userId);

            if (existingProfile != null)
            {
                // Profile already exists, redirect to edit
                return RedirectToAction("EditProfile");
            }

            return View();
        }

        // POST: Account/CreateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfile(UserProfileViewModel model)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login");

            if (!ModelState.IsValid)
                return View(model);

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var profileIdResult = await _context.Database.SqlQueryRaw<int>(
                "EXEC HRS.sp_UpsertUserProfile @UserId, @FirstName, @LastName, @DateOfBirth, @Gender, @Height, @Weight",
                new SqlParameter("@UserId", userId),
                new SqlParameter("@FirstName", model.FirstName),
                new SqlParameter("@LastName", model.LastName),
                new SqlParameter("@DateOfBirth", model.DateOfBirth),
                new SqlParameter("@Gender", model.Gender),
                new SqlParameter("@Height", (object?)model.Height ?? DBNull.Value),
                new SqlParameter("@Weight", (object?)model.Weight ?? DBNull.Value)
            ).ToListAsync();

            var profileId = profileIdResult.FirstOrDefault();

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            await _auditService.LogActionAsync(
                userId: userId,
                action: "INSERT",
                tableName: "UserProfiles",
                recordId: profileId,
                newValues: $"Name: {model.FirstName} {model.LastName}",
                ipAddress: ipAddress
            );

            TempData["SuccessMessage"] = "Profile created successfully!";
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/EditProfile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login");

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
                return RedirectToAction("CreateProfile");

            var model = new UserProfileViewModel
            {
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                DateOfBirth = profile.DateOfBirth,
                Gender = profile.Gender,
                Height = profile.Height,
                Weight = profile.Weight
            };

            return View(model);
        }

        // POST: Account/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(UserProfileViewModel model)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login");

            if (!ModelState.IsValid)
                return View(model);

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
                return RedirectToAction("CreateProfile");

            var oldValues = $"Name: {profile.FirstName} {profile.LastName}, Height: {profile.Height}, Weight: {profile.Weight}";

            var profileIdResult = await _context.Database.SqlQueryRaw<int>(
                "EXEC HRS.sp_UpsertUserProfile @UserId, @FirstName, @LastName, @DateOfBirth, @Gender, @Height, @Weight",
                new SqlParameter("@UserId", userId),
                new SqlParameter("@FirstName", model.FirstName),
                new SqlParameter("@LastName", model.LastName),
                new SqlParameter("@DateOfBirth", model.DateOfBirth),
                new SqlParameter("@Gender", model.Gender),
                new SqlParameter("@Height", (object?)model.Height ?? DBNull.Value),
                new SqlParameter("@Weight", (object?)model.Weight ?? DBNull.Value)
            ).ToListAsync();

            var profileId = profileIdResult.FirstOrDefault();

            var newValues = $"Name: {profile.FirstName} {profile.LastName}, Height: {profile.Height}, Weight: {profile.Weight}";
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            
            await _auditService.LogActionAsync(
                userId: userId,
                action: "UPDATE",
                tableName: "UserProfiles",
                recordId: profileId,
                oldValues: oldValues,
                newValues: newValues,
                ipAddress: ipAddress
            );

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction("EditProfile");
        }

        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId").HasValue;
        }
    }
}
