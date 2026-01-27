using HealthRecommendationProject.Data;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthRecommendationProject.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new RiskAnalyticsViewModel();

            // Fetch latest assessment for each unique user, then take the last 15
            viewModel.DiabetesRiskDistribution = await GetDistributionByCategoryAsync("Diabetes");
            viewModel.CardiovascularRiskDistribution = await GetDistributionByCategoryAsync("Cardiovascular");
            viewModel.ObesityRiskDistribution = await GetDistributionByCategoryAsync("Obesity");

            return View(viewModel);
        }

        private async Task<Dictionary<string, int>> GetDistributionByCategoryAsync(string diseaseType)
        {
            // Fetch all recommendations for the category first to avoid complex translation issues
            // and then process the grouping/top-15 in memory or with a simpler query.
            // For 15 users, a simple query is efficient enough.
            var latestRecsByUsers = await _context.HealthRecommendations
                .Where(r => r.DiseaseType == diseaseType)
                .GroupBy(r => r.UserId)
                .Select(g => g.OrderByDescending(r => r.CreatedDate).FirstOrDefault())
                .ToListAsync();

            var top15Unique = latestRecsByUsers
                .Where(r => r != null)
                .OrderByDescending(r => r!.CreatedDate)
                .Take(15)
                .ToList();

            var distribution = new Dictionary<string, int>
            {
                { "Low", 0 },
                { "Moderate", 0 },
                { "High", 0 },
                { "Very High", 0 }
            };

            foreach (var rec in top15Unique)
            {
                if (rec != null && distribution.ContainsKey(rec.RiskLevel))
                {
                    distribution[rec.RiskLevel]++;
                }
            }

            return distribution;
        }
    }
}
