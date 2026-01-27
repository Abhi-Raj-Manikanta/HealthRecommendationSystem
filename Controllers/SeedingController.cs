using HealthRecommendationProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthRecommendationProject.Controllers
{
    public class SeedingController : Controller
    {
        private readonly IDataSeederService _seederService;

        public SeedingController(IDataSeederService seederService)
        {
            _seederService = seederService;
        }

        [HttpGet]
        public async Task<IActionResult> Seed()
        {
            var result = await _seederService.SeedAllDataAsync();
            return Content(result, "text/plain");
        }

        [HttpGet]
        public async Task<IActionResult> SeedSpecificUser(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest("Email is required.");
            }
            var result = await _seederService.SeedSpecificUserAssessmentsAsync(email, 15);
            return Content(result, "text/plain");
        }
    }
}
