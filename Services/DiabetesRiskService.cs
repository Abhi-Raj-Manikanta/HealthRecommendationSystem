using HealthRecommendationProject.Data;
using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace HealthRecommendationProject.Services
{
    public class DiabetesRiskService : IDiabetesRiskService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public DiabetesRiskService(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<(bool Success, string Message, HealthRecommendation? Recommendation)> AssessRiskAsync(
            int userId, DiabetesAssessmentViewModel model, UserProfile profile)
        {
            try
            {
                // Save assessment via SP
                var assessmentIdResult = await _context.Database.SqlQueryRaw<int>(
                    "EXEC HRS.sp_InsertDiabetesAssessment @UserId, @FamilyHistory, @PhysicalActivityLevel, @DietQuality, @FastingGlucose, @HbA1c, @FrequentUrination, @ExcessiveThirst, @UnexplainedWeightLoss, @Fatigue",
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@FamilyHistory", model.FamilyHistory),
                    new SqlParameter("@PhysicalActivityLevel", model.PhysicalActivityLevel),
                    new SqlParameter("@DietQuality", model.DietQuality),
                    new SqlParameter("@FastingGlucose", (object?)model.FastingGlucose ?? DBNull.Value),
                    new SqlParameter("@HbA1c", (object?)model.HbA1c ?? DBNull.Value),
                    new SqlParameter("@FrequentUrination", model.FrequentUrination),
                    new SqlParameter("@ExcessiveThirst", model.ExcessiveThirst),
                    new SqlParameter("@UnexplainedWeightLoss", model.UnexplainedWeightLoss),
                    new SqlParameter("@Fatigue", model.Fatigue)
                ).ToListAsync();

                int assessmentId = assessmentIdResult.FirstOrDefault();

                // Calculate risk score
                decimal riskScore = CalculateRiskScore(model, profile);
                string riskLevel = DetermineRiskLevel(riskScore, model);

                // Generate recommendations
                var recommendation = GenerateRecommendation(userId, riskScore, riskLevel, model, profile);
                
                // Save recommendation via SP
                var recommendationIdResult = await _context.Database.SqlQueryRaw<int>(
                    "EXEC HRS.sp_InsertHealthRecommendation @UserId, @DiseaseType, @RiskLevel, @RiskScore, @RecommendationText, @LifestyleChanges, @DietaryRecommendations, @ExerciseRecommendations, @MedicalAdvice, @AssessmentId",
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@DiseaseType", recommendation.DiseaseType),
                    new SqlParameter("@RiskLevel", recommendation.RiskLevel),
                    new SqlParameter("@RiskScore", (object?)recommendation.RiskScore ?? DBNull.Value),
                    new SqlParameter("@RecommendationText", recommendation.RecommendationText),
                    new SqlParameter("@LifestyleChanges", (object?)recommendation.LifestyleChanges ?? DBNull.Value),
                    new SqlParameter("@DietaryRecommendations", (object?)recommendation.DietaryRecommendations ?? DBNull.Value),
                    new SqlParameter("@ExerciseRecommendations", (object?)recommendation.ExerciseRecommendations ?? DBNull.Value),
                    new SqlParameter("@MedicalAdvice", (object?)recommendation.MedicalAdvice ?? DBNull.Value),
                    new SqlParameter("@AssessmentId", assessmentId)
                ).ToListAsync();

                int recommendationId = recommendationIdResult.FirstOrDefault();
                recommendation.RecommendationId = recommendationId;

                // Log assessment
                await _auditService.LogActionAsync(
                    userId: userId,
                    action: "INSERT",
                    tableName: "DiabetesAssessment",
                    recordId: assessmentId,
                    newValues: $"Risk Level: {riskLevel}, Risk Score: {riskScore}"
                );

                return (true, "Diabetes risk assessment completed successfully!", recommendation);
            }
            catch (Exception ex)
            {
                return (false, $"Assessment failed: {ex.Message}", null);
            }
        }

        private decimal CalculateRiskScore(DiabetesAssessmentViewModel model, UserProfile profile)
        {
            decimal score = 0;

            // Age factor (0-20 points)
            if (profile.Age >= 45 && profile.Age < 55) score += 10;
            else if (profile.Age >= 55 && profile.Age < 65) score += 15;
            else if (profile.Age >= 65) score += 20;

            // BMI factor (0-20 points)
            if (profile.BMI.HasValue)
            {
                if (profile.BMI >= 25 && profile.BMI < 30) score += 10;
                else if (profile.BMI >= 30 && profile.BMI < 35) score += 15;
                else if (profile.BMI >= 35) score += 20;
            }

            // Family history (0-15 points)
            if (model.FamilyHistory) score += 15;

            // Physical activity (0-15 points)
            score += model.PhysicalActivityLevel switch
            {
                "Sedentary" => 15,
                "Light" => 10,
                "Moderate" => 5,
                "Active" => 0,
                _ => 0
            };

            // Diet quality (0-10 points)
            score += model.DietQuality switch
            {
                "Poor" => 10,
                "Fair" => 7,
                "Good" => 3,
                "Excellent" => 0,
                _ => 0
            };

            // Fasting glucose (0-20 points)
            if (model.FastingGlucose.HasValue)
            {
                if (model.FastingGlucose >= 100 && model.FastingGlucose < 126) score += 15; // Prediabetes
                else if (model.FastingGlucose >= 126) score += 20; // Diabetes range
            }

            // HbA1c (0-20 points)
            if (model.HbA1c.HasValue)
            {
                if (model.HbA1c >= 5.7m && model.HbA1c < 6.5m) score += 15; // Prediabetes
                else if (model.HbA1c >= 6.5m) score += 20; // Diabetes range
            }

            // Symptoms (5 points each, max 20)
            if (model.FrequentUrination) score += 5;
            if (model.ExcessiveThirst) score += 5;
            if (model.UnexplainedWeightLoss) score += 5;
            if (model.Fatigue) score += 5;

            return Math.Min(score, 100); // Cap at 100
        }

        private string DetermineRiskLevel(decimal riskScore, DiabetesAssessmentViewModel model)
        {
            // If glucose or HbA1c indicates diabetes, mark as Very High
            if ((model.FastingGlucose.HasValue && model.FastingGlucose >= 126) ||
                (model.HbA1c.HasValue && model.HbA1c >= 6.5m))
            {
                return "Very High";
            }

            // Otherwise use score ranges
            if (riskScore >= 70) return "Very High";
            if (riskScore >= 50) return "High";
            if (riskScore >= 30) return "Moderate";
            return "Low";
        }

        private HealthRecommendation GenerateRecommendation(int userId, decimal riskScore, 
            string riskLevel, DiabetesAssessmentViewModel model, UserProfile profile)
        {
            var recommendation = new HealthRecommendation
            {
                UserId = userId,
                DiseaseType = "Diabetes",
                RiskLevel = riskLevel,
                RiskScore = riskScore,
                CreatedDate = DateTime.Now
            };

            var recommendationText = new StringBuilder();
            var lifestyleChanges = new StringBuilder();
            var dietaryRecommendations = new StringBuilder();
            var exerciseRecommendations = new StringBuilder();
            var medicalAdvice = new StringBuilder();

            // Main recommendation text
            recommendationText.AppendLine($"Based on your assessment, your diabetes risk level is: {riskLevel}");
            recommendationText.AppendLine($"Risk Score: {riskScore:F1}/100");
            recommendationText.AppendLine();

            if (riskLevel == "Very High")
            {
                recommendationText.AppendLine("⚠️ URGENT: Your assessment indicates a very high risk of diabetes or possible diabetes.");
                medicalAdvice.AppendLine("• Schedule an appointment with your healthcare provider immediately");
                medicalAdvice.AppendLine("• Request comprehensive diabetes screening tests (fasting glucose, HbA1c, oral glucose tolerance test)");
                medicalAdvice.AppendLine("• Discuss your symptoms and family history with your doctor");
                
                if (model.FastingGlucose >= 126 || (model.HbA1c.HasValue && model.HbA1c >= 6.5m))
                {
                    medicalAdvice.AppendLine("• Your glucose levels suggest diabetes - immediate medical consultation is essential");
                }
            }
            else if (riskLevel == "High")
            {
                recommendationText.AppendLine("⚠️ Your assessment indicates a high risk of developing diabetes.");
                medicalAdvice.AppendLine("• Schedule a check-up with your healthcare provider within the next month");
                medicalAdvice.AppendLine("• Get your blood glucose and HbA1c levels tested");
                medicalAdvice.AppendLine("• Discuss diabetes prevention strategies with your doctor");
            }
            else if (riskLevel == "Moderate")
            {
                recommendationText.AppendLine("Your assessment indicates a moderate risk of developing diabetes.");
                medicalAdvice.AppendLine("• Schedule a routine check-up and discuss diabetes screening");
                medicalAdvice.AppendLine("• Monitor your blood glucose levels annually");
            }
            else
            {
                recommendationText.AppendLine("✓ Your assessment indicates a low risk of diabetes. Keep up the good work!");
                medicalAdvice.AppendLine("• Continue with regular health check-ups");
                medicalAdvice.AppendLine("• Maintain your healthy lifestyle habits");
            }

            // Lifestyle recommendations
            if (model.PhysicalActivityLevel == "Sedentary" || model.PhysicalActivityLevel == "Light")
            {
                lifestyleChanges.AppendLine("• Increase your physical activity gradually");
                lifestyleChanges.AppendLine("• Aim for at least 150 minutes of moderate exercise per week");
                lifestyleChanges.AppendLine("• Take short walks after meals to help regulate blood sugar");
            }

            if (profile.BMI.HasValue && profile.BMI >= 25)
            {
                lifestyleChanges.AppendLine($"• Your BMI is {profile.BMI:F1}, which is above the healthy range");
                lifestyleChanges.AppendLine("• Aim for gradual weight loss (5-10% of body weight can significantly reduce diabetes risk)");
            }

            // Dietary recommendations
            if (model.DietQuality == "Poor" || model.DietQuality == "Fair")
            {
                dietaryRecommendations.AppendLine("• Focus on whole grains instead of refined carbohydrates");
                dietaryRecommendations.AppendLine("• Increase fiber intake (vegetables, fruits, legumes, whole grains)");
                dietaryRecommendations.AppendLine("• Limit sugary drinks and processed foods");
                dietaryRecommendations.AppendLine("• Choose lean proteins and healthy fats");
                dietaryRecommendations.AppendLine("• Control portion sizes");
                dietaryRecommendations.AppendLine("• Eat regular, balanced meals throughout the day");
            }
            else
            {
                dietaryRecommendations.AppendLine("• Continue your healthy eating habits");
                dietaryRecommendations.AppendLine("• Monitor carbohydrate intake and choose complex carbs");
                dietaryRecommendations.AppendLine("• Stay hydrated with water instead of sugary beverages");
            }

            // Exercise recommendations
            exerciseRecommendations.AppendLine("• Aim for 30 minutes of moderate activity most days of the week");
            exerciseRecommendations.AppendLine("• Include both aerobic exercise (walking, swimming, cycling) and strength training");
            exerciseRecommendations.AppendLine("• Start slowly if you're new to exercise and gradually increase intensity");
            exerciseRecommendations.AppendLine("• Consider activities you enjoy to maintain consistency");

            if (model.FrequentUrination || model.ExcessiveThirst || model.UnexplainedWeightLoss)
            {
                lifestyleChanges.AppendLine("• Monitor your symptoms closely and report any changes to your doctor");
            }

            recommendation.RecommendationText = recommendationText.ToString();
            recommendation.LifestyleChanges = lifestyleChanges.Length > 0 ? lifestyleChanges.ToString() : null;
            recommendation.DietaryRecommendations = dietaryRecommendations.ToString();
            recommendation.ExerciseRecommendations = exerciseRecommendations.ToString();
            recommendation.MedicalAdvice = medicalAdvice.ToString();

            return recommendation;
        }

        public async Task<DiabetesAssessment?> GetLatestAssessmentAsync(int userId)
        {
            return await _context.DiabetesAssessments
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.AssessmentDate)
                .FirstOrDefaultAsync();
        }
    }
}
