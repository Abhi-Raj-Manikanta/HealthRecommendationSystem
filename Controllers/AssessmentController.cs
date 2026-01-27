using HealthRecommendationProject.Data;
using HealthRecommendationProject.Models.ViewModels;
using HealthRecommendationProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthRecommendationProject.Controllers
{
    public class AssessmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IDiabetesRiskService _diabetesService;
        private readonly ICardiovascularRiskService _cardiovascularService;
        private readonly IObesityRiskService _obesityService;

        public AssessmentController(
            ApplicationDbContext context,
            IDiabetesRiskService diabetesService,
            ICardiovascularRiskService cardiovascularService,
            IObesityRiskService obesityService)
        {
            _context = context;
            _diabetesService = diabetesService;
            _cardiovascularService = cardiovascularService;
            _obesityService = obesityService;
        }

        // GET: Assessment/Index
        public IActionResult Index()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            return View();
        }

        // GET: Assessment/Diabetes
        [HttpGet]
        public IActionResult Diabetes()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!HasUserProfile())
            {
                TempData["ErrorMessage"] = "Please create your profile first before taking assessments.";
                return RedirectToAction("CreateProfile", "Account");
            }

            return View();
        }

        // POST: Assessment/Diabetes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Diabetes(DiabetesAssessmentViewModel model)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                TempData["ErrorMessage"] = "Please create your profile first.";
                return RedirectToAction("CreateProfile", "Account");
            }

            var result = await _diabetesService.AssessRiskAsync(userId, model, profile);

            if (result.Success && result.Recommendation != null)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Details", "Recommendations", new { id = result.Recommendation.RecommendationId });
            }

            ModelState.AddModelError("", result.Message);
            return View(model);
        }

        // GET: Assessment/Cardiovascular
        [HttpGet]
        public IActionResult Cardiovascular()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!HasUserProfile())
            {
                TempData["ErrorMessage"] = "Please create your profile first before taking assessments.";
                return RedirectToAction("CreateProfile", "Account");
            }

            return View();
        }

        // POST: Assessment/Cardiovascular
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cardiovascular(CardiovascularAssessmentViewModel model)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                TempData["ErrorMessage"] = "Please create your profile first.";
                return RedirectToAction("CreateProfile", "Account");
            }

            var result = await _cardiovascularService.AssessRiskAsync(userId, model, profile);

            if (result.Success && result.Recommendation != null)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Details", "Recommendations", new { id = result.Recommendation.RecommendationId });
            }

            ModelState.AddModelError("", result.Message);
            return View(model);
        }

        // GET: Assessment/Obesity
        [HttpGet]
        public IActionResult Obesity()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!HasUserProfile())
            {
                TempData["ErrorMessage"] = "Please create your profile first before taking assessments.";
                return RedirectToAction("CreateProfile", "Account");
            }

            return View();
        }

        // POST: Assessment/Obesity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Obesity(ObesityAssessmentViewModel model)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                TempData["ErrorMessage"] = "Please create your profile first.";
                return RedirectToAction("CreateProfile", "Account");
            }

            var result = await _obesityService.AssessRiskAsync(userId, model, profile);

            if (result.Success && result.Recommendation != null)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Details", "Recommendations", new { id = result.Recommendation.RecommendationId });
            }

            ModelState.AddModelError("", result.Message);
            return View(model);
        }

        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId").HasValue;
        }

        private bool HasUserProfile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return false;

            return _context.UserProfiles.Any(p => p.UserId == userId.Value);
        }
    }
}
