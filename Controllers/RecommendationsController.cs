using HealthRecommendationProject.Data;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace HealthRecommendationProject.Controllers
{
    public class RecommendationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecommendationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Recommendations/Index
        public async Task<IActionResult> Index()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            
            var recommendations = await _context.HealthRecommendations
                .AsNoTracking()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();

            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.UserProfile)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            var viewModel = new RecommendationsViewModel
            {
                Recommendations = recommendations,
                UserName = user?.UserProfile != null ? $"{user.UserProfile.FirstName} {user.UserProfile.LastName}" : user?.Email ?? "User",
                HasDiabetesAssessment = await _context.DiabetesAssessments.AsNoTracking().AnyAsync(d => d.UserId == userId),
                HasCardiovascularAssessment = await _context.CardiovascularAssessments.AsNoTracking().AnyAsync(c => c.UserId == userId),
                HasObesityAssessment = await _context.ObesityAssessments.AsNoTracking().AnyAsync(o => o.UserId == userId),
                
                // Fetch latest individual risk reports for the snapshot boxes
                LatestDiabetesRisk = recommendations.FirstOrDefault(r => r.DiseaseType == "Diabetes"),
                LatestCardioRisk = recommendations.FirstOrDefault(r => r.DiseaseType == "Cardiovascular"),
                LatestObesityRisk = recommendations.FirstOrDefault(r => r.DiseaseType == "Obesity")
            };

            return View(viewModel);
        }

        // GET: Recommendations/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var recommendation = await _context.HealthRecommendations
                .FirstOrDefaultAsync(r => r.RecommendationId == id && r.UserId == userId);

            if (recommendation == null)
            {
                TempData["ErrorMessage"] = "Recommendation not found.";
                return RedirectToAction("Index");
            }

            return View(recommendation);
        }

        // POST: Recommendations/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int recommendationId)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;

            try
            {
                Console.WriteLine($"[DEBUG] Attempting to delete report ID {recommendationId} for user {userId}");
                
                // Direct deletion without pre-check to avoid any lock contention
                var pId = new SqlParameter("@RecommendationId", recommendationId);
                var pUser = new SqlParameter("@UserId", userId);

                // Set a command timeout to prevent indefinite hangs
                _context.Database.SetCommandTimeout(30); 

                var rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC HRS.sp_DeleteHealthRecommendation @RecommendationId, @UserId",
                    pId, pUser);

                Console.WriteLine($"[DEBUG] Deletion completed. Rows affected: {rowsAffected}");
                
                TempData["SuccessMessage"] = "Clinical report deleted successfully.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Deletion failed: {ex.Message}");
                TempData["ErrorMessage"] = $"Database Error: {ex.InnerException?.Message ?? ex.Message}";
            }

            return RedirectToAction("Index");
        }

        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId").HasValue;
        }
    }
}
