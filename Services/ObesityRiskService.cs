using HealthRecommendationProject.Data;
using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace HealthRecommendationProject.Services
{
    public class ObesityRiskService : IObesityRiskService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public ObesityRiskService(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<(bool Success, string Message, HealthRecommendation? Recommendation)> AssessRiskAsync(
            int userId, ObesityAssessmentViewModel model, UserProfile profile)
        {
            try
            {
                // Calculate BMI from profile if not provided
                decimal? bmi = profile.BMI;

                // Save assessment via SP
                var assessmentIdResult = await _context.Database.SqlQueryRaw<int>(
                    "EXEC HRS.sp_InsertObesityAssessment @UserId, @BMI, @WaistCircumference, @PhysicalActivityLevel, @DietaryHabits, @MealsPerDay, @SnackingFrequency, @WaterIntake, @SleepHours, @StressLevel, @EmotionalEating",
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@BMI", (object?)bmi ?? DBNull.Value),
                    new SqlParameter("@WaistCircumference", (object?)model.WaistCircumference ?? DBNull.Value),
                    new SqlParameter("@PhysicalActivityLevel", model.PhysicalActivityLevel),
                    new SqlParameter("@DietaryHabits", model.DietaryHabits),
                    new SqlParameter("@MealsPerDay", model.MealsPerDay),
                    new SqlParameter("@SnackingFrequency", model.SnackingFrequency),
                    new SqlParameter("@WaterIntake", model.WaterIntake),
                    new SqlParameter("@SleepHours", model.SleepHours),
                    new SqlParameter("@StressLevel", model.StressLevel),
                    new SqlParameter("@EmotionalEating", model.EmotionalEating)
                ).ToListAsync();

                int assessmentId = assessmentIdResult.FirstOrDefault();

                // Calculate risk score
                decimal riskScore = CalculateRiskScore(model, profile, bmi);
                string riskLevel = DetermineRiskLevel(riskScore, bmi);

                // Generate recommendations
                var recommendation = GenerateRecommendation(userId, riskScore, riskLevel, model, profile, bmi);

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
                    tableName: "ObesityAssessment",
                    recordId: assessmentId,
                    newValues: $"Risk Level: {riskLevel}, Risk Score: {riskScore}, BMI: {bmi}"
                );

                return (true, "Obesity risk assessment completed successfully!", recommendation);
            }
            catch (Exception ex)
            {
                return (false, $"Assessment failed: {ex.Message}", null);
            }
        }

        private decimal CalculateRiskScore(ObesityAssessmentViewModel model, UserProfile profile, decimal? bmi)
        {
            decimal score = 0;

            // BMI factor (0-30 points) - Primary indicator
            if (bmi.HasValue)
            {
                if (bmi >= 40) score += 30; // Class III Obesity (Severe)
                else if (bmi >= 35) score += 25; // Class II Obesity (Moderate)
                else if (bmi >= 30) score += 20; // Class I Obesity
                else if (bmi >= 25) score += 10; // Overweight
                else if (bmi < 18.5m) score += 5; // Underweight (also a concern)
            }

            // Waist circumference (0-15 points)
            if (model.WaistCircumference.HasValue)
            {
                if (profile.Gender == "Male" && model.WaistCircumference > 102) // > 40 inches
                    score += 15;
                else if (profile.Gender == "Female" && model.WaistCircumference > 88) // > 35 inches
                    score += 15;
                else if (profile.Gender == "Male" && model.WaistCircumference > 94) // > 37 inches
                    score += 10;
                else if (profile.Gender == "Female" && model.WaistCircumference > 80) // > 31.5 inches
                    score += 10;
            }

            // Physical activity level (0-15 points)
            score += model.PhysicalActivityLevel switch
            {
                "Sedentary" => 15,
                "Light" => 10,
                "Moderate" => 5,
                "Active" => 0,
                _ => 0
            };

            // Dietary habits (0-15 points)
            score += model.DietaryHabits switch
            {
                "Poor" => 15,
                "Fair" => 10,
                "Good" => 5,
                "Excellent" => 0,
                _ => 0
            };

            // Meals per day (0-5 points)
            if (model.MealsPerDay <= 2) score += 5; // Too few meals can slow metabolism
            else if (model.MealsPerDay >= 6) score += 3; // Too many meals might indicate overeating

            // Snacking frequency (0-10 points)
            score += model.SnackingFrequency switch
            {
                "Very Often" => 10,
                "Often" => 7,
                "Sometimes" => 3,
                "Rarely" => 0,
                _ => 0
            };

            // Water intake (0-5 points)
            score += model.WaterIntake switch
            {
                "Less than 4 cups" => 5,
                "4-6 cups" => 3,
                "7-8 cups" => 0,
                "More than 8 cups" => 0,
                _ => 0
            };

            // Sleep hours (0-10 points)
            if (model.SleepHours < 6m) score += 10; // Too little sleep
            else if (model.SleepHours > 9m) score += 7; // Too much sleep
            else if (model.SleepHours < 7m) score += 5; // Slightly insufficient

            // Stress level (0-10 points)
            score += model.StressLevel switch
            {
                "High" => 10,
                "Moderate" => 5,
                "Low" => 0,
                _ => 0
            };

            // Emotional eating (0-10 points)
            if (model.EmotionalEating) score += 10;

            return Math.Min(score, 100); // Cap at 100
        }

        private string DetermineRiskLevel(decimal riskScore, decimal? bmi)
        {
            // BMI-based classification takes precedence
            if (bmi.HasValue)
            {
                if (bmi >= 40) return "Very High"; // Class III Obesity
                if (bmi >= 35) return "Very High"; // Class II Obesity
                if (bmi >= 30) return "High"; // Class I Obesity
            }

            // Otherwise use score ranges
            if (riskScore >= 70) return "Very High";
            if (riskScore >= 50) return "High";
            if (riskScore >= 30) return "Moderate";
            return "Low";
        }

        private HealthRecommendation GenerateRecommendation(int userId, decimal riskScore, 
            string riskLevel, ObesityAssessmentViewModel model, UserProfile profile, decimal? bmi)
        {
            var recommendation = new HealthRecommendation
            {
                UserId = userId,
                DiseaseType = "Obesity",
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
            recommendationText.AppendLine($"Based on your assessment, your obesity risk level is: {riskLevel}");
            recommendationText.AppendLine($"Risk Score: {riskScore:F1}/100");
            
            if (bmi.HasValue)
            {
                recommendationText.AppendLine($"Your BMI: {bmi:F1}");
                recommendationText.AppendLine($"BMI Category: {GetBMICategory(bmi.Value)}");
            }
            recommendationText.AppendLine();

            if (riskLevel == "Very High")
            {
                recommendationText.AppendLine("⚠️ URGENT: Your assessment indicates a very high obesity risk or severe obesity.");
                medicalAdvice.AppendLine("• Schedule an appointment with your healthcare provider as soon as possible");
                medicalAdvice.AppendLine("• Request a comprehensive metabolic evaluation");
                medicalAdvice.AppendLine("• Discuss weight management options including medical supervision");
                medicalAdvice.AppendLine("• Consider consulting with a registered dietitian");
                medicalAdvice.AppendLine("• Screen for obesity-related conditions (diabetes, heart disease, sleep apnea)");
                
                if (bmi >= 40)
                {
                    medicalAdvice.AppendLine("• Discuss bariatric surgery options if appropriate");
                    medicalAdvice.AppendLine("• Consider medically supervised weight loss programs");
                }
            }
            else if (riskLevel == "High")
            {
                recommendationText.AppendLine("⚠️ Your assessment indicates a high obesity risk.");
                medicalAdvice.AppendLine("• Schedule a check-up with your healthcare provider");
                medicalAdvice.AppendLine("• Get screened for obesity-related health conditions");
                medicalAdvice.AppendLine("• Discuss a personalized weight management plan");
                medicalAdvice.AppendLine("• Consider working with a registered dietitian or nutritionist");
            }
            else if (riskLevel == "Moderate")
            {
                recommendationText.AppendLine("Your assessment indicates a moderate obesity risk.");
                medicalAdvice.AppendLine("• Schedule a routine check-up to discuss weight management");
                medicalAdvice.AppendLine("• Monitor your weight and BMI regularly");
                medicalAdvice.AppendLine("• Focus on preventing further weight gain");
            }
            else
            {
                recommendationText.AppendLine("✓ Your assessment indicates a low obesity risk. Maintain your healthy habits!");
                medicalAdvice.AppendLine("• Continue with regular health check-ups");
                medicalAdvice.AppendLine("• Maintain your current healthy weight");
            }

            // Weight management recommendations
            if (bmi.HasValue && bmi >= 25)
            {
                lifestyleChanges.AppendLine($"• Your current BMI is {bmi:F1} - aim for gradual weight loss");
                lifestyleChanges.AppendLine("• Set realistic goals: 0.5-1 kg (1-2 lbs) per week");
                lifestyleChanges.AppendLine("• Focus on sustainable lifestyle changes, not quick fixes");
                lifestyleChanges.AppendLine("• Track your food intake and physical activity");
                lifestyleChanges.AppendLine("• Weigh yourself weekly at the same time");
            }

            // Dietary recommendations
            if (model.DietaryHabits == "Poor" || model.DietaryHabits == "Fair")
            {
                dietaryRecommendations.AppendLine("• Create a calorie deficit through portion control");
                dietaryRecommendations.AppendLine("• Fill half your plate with vegetables and fruits");
                dietaryRecommendations.AppendLine("• Choose whole grains over refined carbohydrates");
                dietaryRecommendations.AppendLine("• Select lean proteins (chicken, fish, legumes, tofu)");
                dietaryRecommendations.AppendLine("• Limit processed and high-calorie foods");
                dietaryRecommendations.AppendLine("• Reduce added sugars and sweetened beverages");
                dietaryRecommendations.AppendLine("• Use smaller plates to control portions");
            }
            else
            {
                dietaryRecommendations.AppendLine("• Continue your healthy eating habits");
                dietaryRecommendations.AppendLine("• Maintain portion control");
                dietaryRecommendations.AppendLine("• Stay mindful of calorie intake");
            }

            // Meal timing and frequency
            if (model.MealsPerDay <= 2)
            {
                dietaryRecommendations.AppendLine("• Eat 3-5 smaller meals throughout the day to maintain metabolism");
            }
            else if (model.MealsPerDay >= 6)
            {
                dietaryRecommendations.AppendLine("• Consider reducing meal frequency and focusing on portion sizes");
            }

            // Snacking recommendations
            if (model.SnackingFrequency == "Often" || model.SnackingFrequency == "Very Often")
            {
                dietaryRecommendations.AppendLine("• Choose healthy snacks (fruits, vegetables, nuts in moderation)");
                dietaryRecommendations.AppendLine("• Avoid mindless snacking - eat only when hungry");
                dietaryRecommendations.AppendLine("• Keep unhealthy snacks out of sight");
            }

            // Water intake
            if (model.WaterIntake == "Less than 4 cups" || model.WaterIntake == "4-6 cups")
            {
                dietaryRecommendations.AppendLine("• Increase water intake to 8-10 cups per day");
                dietaryRecommendations.AppendLine("• Drink water before meals to help with portion control");
                dietaryRecommendations.AppendLine("• Replace sugary drinks with water");
            }

            // Physical activity recommendations
            if (model.PhysicalActivityLevel == "Sedentary" || model.PhysicalActivityLevel == "Light")
            {
                exerciseRecommendations.AppendLine("• Start with 150 minutes of moderate activity per week");
                exerciseRecommendations.AppendLine("• Begin with low-impact activities (walking, swimming, cycling)");
                exerciseRecommendations.AppendLine("• Gradually increase duration and intensity");
                exerciseRecommendations.AppendLine("• Break exercise into 10-15 minute sessions if needed");
                exerciseRecommendations.AppendLine("• Find activities you enjoy to maintain consistency");
            }
            else
            {
                exerciseRecommendations.AppendLine("• Continue your regular physical activity");
                exerciseRecommendations.AppendLine("• Aim for 250-300 minutes per week for weight loss");
            }

            exerciseRecommendations.AppendLine("• Include strength training 2-3 times per week to build muscle");
            exerciseRecommendations.AppendLine("• Increase daily movement (take stairs, park farther away, stand more)");
            exerciseRecommendations.AppendLine("• Consider using a fitness tracker to monitor activity");

            // Sleep recommendations
            if (model.SleepHours < 7m || model.SleepHours > 9m)
            {
                lifestyleChanges.AppendLine($"• Your sleep duration ({model.SleepHours} hours) is not optimal");
                lifestyleChanges.AppendLine("• Aim for 7-9 hours of quality sleep per night");
                lifestyleChanges.AppendLine("• Establish a consistent sleep schedule");
                lifestyleChanges.AppendLine("• Create a relaxing bedtime routine");
                lifestyleChanges.AppendLine("• Avoid screens 1 hour before bedtime");
            }

            // Stress and emotional eating
            if (model.StressLevel == "High" || model.StressLevel == "Moderate" || model.EmotionalEating)
            {
                lifestyleChanges.AppendLine("• Address stress and emotional eating patterns");
                lifestyleChanges.AppendLine("• Practice stress management techniques (meditation, yoga, deep breathing)");
                lifestyleChanges.AppendLine("• Find non-food ways to cope with emotions (exercise, hobbies, socializing)");
                lifestyleChanges.AppendLine("• Consider counseling or therapy for emotional eating");
                lifestyleChanges.AppendLine("• Keep a food and mood journal to identify triggers");
            }

            // Waist circumference
            if (model.WaistCircumference.HasValue)
            {
                bool highRisk = (profile.Gender == "Male" && model.WaistCircumference > 102) ||
                               (profile.Gender == "Female" && model.WaistCircumference > 88);
                
                if (highRisk)
                {
                    lifestyleChanges.AppendLine($"• Your waist circumference ({model.WaistCircumference} cm) indicates increased health risk");
                    lifestyleChanges.AppendLine("• Focus on reducing abdominal fat through diet and exercise");
                    lifestyleChanges.AppendLine("• Measure waist circumference monthly to track progress");
                }
            }

            recommendation.RecommendationText = recommendationText.ToString();
            recommendation.LifestyleChanges = lifestyleChanges.Length > 0 ? lifestyleChanges.ToString() : null;
            recommendation.DietaryRecommendations = dietaryRecommendations.ToString();
            recommendation.ExerciseRecommendations = exerciseRecommendations.ToString();
            recommendation.MedicalAdvice = medicalAdvice.ToString();

            return recommendation;
        }

        private string GetBMICategory(decimal bmi)
        {
            if (bmi < 18.5m) return "Underweight";
            if (bmi < 25m) return "Normal Weight";
            if (bmi < 30m) return "Overweight";
            if (bmi < 35m) return "Class I Obesity";
            if (bmi < 40m) return "Class II Obesity";
            return "Class III Obesity (Severe)";
        }

        public async Task<ObesityAssessment?> GetLatestAssessmentAsync(int userId)
        {
            return await _context.ObesityAssessments
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.AssessmentDate)
                .FirstOrDefaultAsync();
        }
    }
}
