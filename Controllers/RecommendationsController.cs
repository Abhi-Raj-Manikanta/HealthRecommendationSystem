using HealthRecommendationProject.Data;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();

            var user = await _context.Users
                .Include(u => u.UserProfile)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            var viewModel = new RecommendationsViewModel
            {
                Recommendations = recommendations,
                UserName = user?.UserProfile != null ? $"{user.UserProfile.FirstName} {user.UserProfile.LastName}" : user?.Email ?? "User",
                HasDiabetesAssessment = await _context.DiabetesAssessments.AnyAsync(d => d.UserId == userId),
                HasCardiovascularAssessment = await _context.CardiovascularAssessments.AnyAsync(c => c.UserId == userId),
                HasObesityAssessment = await _context.ObesityAssessments.AnyAsync(o => o.UserId == userId)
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

        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId").HasValue;
        }
    }
}
