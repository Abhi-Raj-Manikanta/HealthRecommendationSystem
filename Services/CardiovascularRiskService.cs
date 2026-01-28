using HealthRecommendationProject.Data;
using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace HealthRecommendationProject.Services
{
    public class CardiovascularRiskService : ICardiovascularRiskService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public CardiovascularRiskService(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<(bool Success, string Message, HealthRecommendation? Recommendation)> AssessRiskAsync(
            int userId, CardiovascularAssessmentViewModel model, UserProfile profile)
        {
            try
            {
                // Save assessment via SP
                var assessmentIdResult = await _context.Database.SqlQueryRaw<int>(
                    "EXEC HRS.sp_InsertCardiovascularAssessment @UserId, @SmokingStatus, @BloodPressureSystolic, @BloodPressureDiastolic, @CholesterolTotal, @CholesterolHDL, @CholesterolLDL, @FamilyHistory, @ExerciseFrequency, @ChestPain, @Shortness, @StressLevel",
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@SmokingStatus", model.SmokingStatus),
                    new SqlParameter("@BloodPressureSystolic", (object?)model.BloodPressureSystolic ?? DBNull.Value),
                    new SqlParameter("@BloodPressureDiastolic", (object?)model.BloodPressureDiastolic ?? DBNull.Value),
                    new SqlParameter("@CholesterolTotal", (object?)model.CholesterolTotal ?? DBNull.Value),
                    new SqlParameter("@CholesterolHDL", (object?)model.CholesterolHDL ?? DBNull.Value),
                    new SqlParameter("@CholesterolLDL", (object?)model.CholesterolLDL ?? DBNull.Value),
                    new SqlParameter("@FamilyHistory", model.FamilyHistory),
                    new SqlParameter("@ExerciseFrequency", model.ExerciseFrequency),
                    new SqlParameter("@ChestPain", model.ChestPain),
                    new SqlParameter("@Shortness", model.Shortness),
                    new SqlParameter("@StressLevel", model.StressLevel)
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
                    tableName: "CardiovascularAssessment",
                    recordId: assessmentId,
                    newValues: $"Risk Level: {riskLevel}, Risk Score: {riskScore}"
                );

                return (true, "Cardiovascular risk assessment completed successfully!", recommendation);
            }
            catch (Exception ex)
            {
                return (false, $"Assessment failed: {ex.Message}", null);
            }
        }

        private decimal CalculateRiskScore(CardiovascularAssessmentViewModel model, UserProfile profile)
        {
            decimal score = 0;

            // Age and gender factor (0-20 points)
            if (profile.Gender == "Male")
            {
                if (profile.Age >= 45 && profile.Age < 55) score += 10;
                else if (profile.Age >= 55 && profile.Age < 65) score += 15;
                else if (profile.Age >= 65) score += 20;
            }
            else if (profile.Gender == "Female")
            {
                if (profile.Age >= 55 && profile.Age < 65) score += 10;
                else if (profile.Age >= 65 && profile.Age < 75) score += 15;
                else if (profile.Age >= 75) score += 20;
            }

            // Smoking status (0-20 points)
            score += model.SmokingStatus switch
            {
                "Current" => 20,
                "Former" => 10,
                "Never" => 0,
                _ => 0
            };

            // Blood pressure (0-15 points)
            if (model.BloodPressureSystolic.HasValue && model.BloodPressureDiastolic.HasValue)
            {
                if (model.BloodPressureSystolic >= 180 || model.BloodPressureDiastolic >= 120)
                    score += 15; // Stage 2 hypertension
                else if (model.BloodPressureSystolic >= 140 || model.BloodPressureDiastolic >= 90)
                    score += 12; // Stage 1 hypertension
                else if (model.BloodPressureSystolic >= 130 || model.BloodPressureDiastolic >= 80)
                    score += 8; // Elevated
                else if (model.BloodPressureSystolic >= 120 && model.BloodPressureDiastolic < 80)
                    score += 4; // Elevated systolic
            }

            // Total cholesterol (0-10 points)
            if (model.CholesterolTotal.HasValue)
            {
                if (model.CholesterolTotal >= 240) score += 10; // High
                else if (model.CholesterolTotal >= 200) score += 6; // Borderline high
            }

            // HDL cholesterol (0-10 points) - Low HDL is bad
            if (model.CholesterolHDL.HasValue)
            {
                if (profile.Gender == "Male" && model.CholesterolHDL < 40) score += 10;
                else if (profile.Gender == "Female" && model.CholesterolHDL < 50) score += 10;
                else if (model.CholesterolHDL >= 60) score -= 5; // Protective factor
            }

            // LDL cholesterol (0-10 points)
            if (model.CholesterolLDL.HasValue)
            {
                if (model.CholesterolLDL >= 190) score += 10; // Very high
                else if (model.CholesterolLDL >= 160) score += 8; // High
                else if (model.CholesterolLDL >= 130) score += 5; // Borderline high
                else if (model.CholesterolLDL >= 100) score += 2; // Near optimal
            }

            // Family history (0-15 points)
            if (model.FamilyHistory) score += 15;

            // Exercise frequency (0-10 points)
            score += model.ExerciseFrequency switch
            {
                "None" => 10,
                "1-2 days/week" => 7,
                "3-4 days/week" => 3,
                "5+ days/week" => 0,
                _ => 0
            };

            // Symptoms (10 points each)
            if (model.ChestPain) score += 10;
            if (model.Shortness) score += 10;

            // Stress level (0-10 points)
            score += model.StressLevel switch
            {
                "High" => 10,
                "Moderate" => 5,
                "Low" => 0,
                _ => 0
            };

            // BMI factor (0-10 points)
            if (profile.BMI.HasValue)
            {
                if (profile.BMI >= 30) score += 10; // Obese
                else if (profile.BMI >= 25) score += 5; // Overweight
            }

            return Math.Max(0, Math.Min(score, 100)); // Cap between 0-100
        }

        private string DetermineRiskLevel(decimal riskScore, CardiovascularAssessmentViewModel model)
        {
            // If experiencing symptoms, mark as Very High
            if (model.ChestPain || model.Shortness)
            {
                return "Very High";
            }

            // Critical blood pressure or current smoker with high score
            if ((model.BloodPressureSystolic >= 180 || model.BloodPressureDiastolic >= 120) ||
                (model.SmokingStatus == "Current" && riskScore >= 60))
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
            string riskLevel, CardiovascularAssessmentViewModel model, UserProfile profile)
        {
            var recommendation = new HealthRecommendation
            {
                UserId = userId,
                DiseaseType = "Cardiovascular",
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
            recommendationText.AppendLine($"Based on your assessment, your cardiovascular risk level is: {riskLevel}");
            recommendationText.AppendLine($"Risk Score: {riskScore:F1}/100");
            recommendationText.AppendLine();

            if (riskLevel == "Very High")
            {
                recommendationText.AppendLine("⚠️ URGENT: Your assessment indicates a very high cardiovascular risk.");
                medicalAdvice.AppendLine("• Seek immediate medical attention, especially if experiencing chest pain or shortness of breath");
                medicalAdvice.AppendLine("• Schedule a comprehensive cardiovascular evaluation");
                medicalAdvice.AppendLine("• Discuss your symptoms, family history, and risk factors with a cardiologist");
                
                if (model.ChestPain || model.Shortness)
                {
                    medicalAdvice.AppendLine("• ⚠️ CRITICAL: Chest pain and shortness of breath require immediate medical evaluation");
                    medicalAdvice.AppendLine("• If symptoms are severe or sudden, call emergency services immediately");
                }
            }
            else if (riskLevel == "High")
            {
                recommendationText.AppendLine("⚠️ Your assessment indicates a high cardiovascular risk.");
                medicalAdvice.AppendLine("• Schedule an appointment with your healthcare provider within 1-2 weeks");
                medicalAdvice.AppendLine("• Request a complete cardiovascular screening");
                medicalAdvice.AppendLine("• Discuss medication options if lifestyle changes aren't sufficient");
            }
            else if (riskLevel == "Moderate")
            {
                recommendationText.AppendLine("Your assessment indicates a moderate cardiovascular risk.");
                medicalAdvice.AppendLine("• Schedule a check-up with your healthcare provider");
                medicalAdvice.AppendLine("• Get your blood pressure and cholesterol checked regularly");
                medicalAdvice.AppendLine("• Discuss prevention strategies with your doctor");
            }
            else
            {
                recommendationText.AppendLine("✓ Your assessment indicates a low cardiovascular risk. Maintain your healthy habits!");
                medicalAdvice.AppendLine("• Continue with regular health check-ups");
                medicalAdvice.AppendLine("• Monitor blood pressure and cholesterol annually");
            }

            // Smoking recommendations
            if (model.SmokingStatus == "Current")
            {
                lifestyleChanges.AppendLine("• ⚠️ CRITICAL: Quit smoking immediately - this is the single most important change you can make");
                lifestyleChanges.AppendLine("• Seek smoking cessation support (counseling, nicotine replacement therapy, medications)");
                lifestyleChanges.AppendLine("• Join a quit-smoking program or support group");
            }
            else if (model.SmokingStatus == "Former")
            {
                lifestyleChanges.AppendLine("• Congratulations on quitting smoking! Continue to avoid tobacco");
            }

            // Blood pressure recommendations
            if (model.BloodPressureSystolic.HasValue && model.BloodPressureSystolic >= 130)
            {
                lifestyleChanges.AppendLine($"• Your blood pressure ({model.BloodPressureSystolic}/{model.BloodPressureDiastolic}) is elevated");
                lifestyleChanges.AppendLine("• Reduce sodium intake to less than 2,300 mg per day");
                lifestyleChanges.AppendLine("• Monitor blood pressure regularly at home");
                dietaryRecommendations.AppendLine("• Follow the DASH diet (Dietary Approaches to Stop Hypertension)");
                dietaryRecommendations.AppendLine("• Limit processed foods high in sodium");
            }

            // Cholesterol recommendations
            if (model.CholesterolTotal.HasValue && model.CholesterolTotal >= 200)
            {
                dietaryRecommendations.AppendLine("• Reduce saturated fat and trans fat intake");
                dietaryRecommendations.AppendLine("• Increase omega-3 fatty acids (fatty fish, walnuts, flaxseeds)");
                dietaryRecommendations.AppendLine("• Add more soluble fiber (oats, beans, fruits)");
                dietaryRecommendations.AppendLine("• Choose lean proteins and plant-based options");
            }

            // General dietary recommendations
            dietaryRecommendations.AppendLine("• Eat plenty of fruits and vegetables (aim for 5-9 servings daily)");
            dietaryRecommendations.AppendLine("• Choose whole grains over refined grains");
            dietaryRecommendations.AppendLine("• Limit alcohol consumption");
            dietaryRecommendations.AppendLine("• Reduce added sugars and sweetened beverages");

            // Exercise recommendations
            if (model.ExerciseFrequency == "None" || model.ExerciseFrequency == "1-2 days/week")
            {
                exerciseRecommendations.AppendLine("• Aim for at least 150 minutes of moderate aerobic activity per week");
                exerciseRecommendations.AppendLine("• Start slowly and gradually increase duration and intensity");
                exerciseRecommendations.AppendLine("• Include activities like brisk walking, swimming, or cycling");
            }
            else
            {
                exerciseRecommendations.AppendLine("• Continue your regular exercise routine");
                exerciseRecommendations.AppendLine("• Maintain at least 150 minutes of moderate activity per week");
            }

            exerciseRecommendations.AppendLine("• Add strength training exercises 2-3 times per week");
            exerciseRecommendations.AppendLine("• Include flexibility and balance exercises");

            // Stress management
            if (model.StressLevel == "High" || model.StressLevel == "Moderate")
            {
                lifestyleChanges.AppendLine("• Practice stress reduction techniques (meditation, deep breathing, yoga)");
                lifestyleChanges.AppendLine("• Ensure adequate sleep (7-9 hours per night)");
                lifestyleChanges.AppendLine("• Consider counseling or stress management programs");
            }

            // Weight management
            if (profile.BMI.HasValue && profile.BMI >= 25)
            {
                lifestyleChanges.AppendLine($"• Your BMI is {profile.BMI:F1} - aim for gradual weight loss");
                lifestyleChanges.AppendLine("• Losing 5-10% of body weight can significantly reduce cardiovascular risk");
            }

            recommendation.RecommendationText = recommendationText.ToString();
            recommendation.LifestyleChanges = lifestyleChanges.Length > 0 ? lifestyleChanges.ToString() : null;
            recommendation.DietaryRecommendations = dietaryRecommendations.ToString();
            recommendation.ExerciseRecommendations = exerciseRecommendations.ToString();
            recommendation.MedicalAdvice = medicalAdvice.ToString();

            return recommendation;
        }

        public async Task<CardiovascularAssessment?> GetLatestAssessmentAsync(int userId)
        {
            return await _context.CardiovascularAssessments
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.AssessmentDate)
                .FirstOrDefaultAsync();
        }
    }
}
