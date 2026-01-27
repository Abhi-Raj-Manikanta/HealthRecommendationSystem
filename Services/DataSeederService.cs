using HealthRecommendationProject.Data;
using HealthRecommendationProject.Data.Entities;
using HealthRecommendationProject.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace HealthRecommendationProject.Services
{
    public interface IDataSeederService
    {
        Task<string> SeedAllDataAsync();
        Task<string> SeedSpecificUserAssessmentsAsync(string email, int countPerType);
    }

    public class DataSeederService : IDataSeederService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthenticationService _authService;
        private readonly IDiabetesRiskService _diabetesService;
        private readonly ICardiovascularRiskService _cardiovascularService;
        private readonly IObesityRiskService _obesityService;

        public DataSeederService(
            ApplicationDbContext context,
            IAuthenticationService authService,
            IDiabetesRiskService diabetesService,
            ICardiovascularRiskService cardiovascularService,
            IObesityRiskService obesityService)
        {
            _context = context;
            _authService = authService;
            _diabetesService = diabetesService;
            _cardiovascularService = cardiovascularService;
            _obesityService = obesityService;
        }

        public async Task<string> SeedAllDataAsync()
        {
            var results = new List<string>();
            var random = new Random();

            string[] firstNames = { "James", "Mary", "John", "Patricia", "Robert", "Jennifer", "Michael", "Linda", "William", "Elizabeth", "David", "Barbara", "Richard", "Susan", "Joseph" };
            string[] lastNames = { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson" };
            string[] genders = { "Male", "Female" };
            string[] activityLevels = { "Sedentary", "Light", "Moderate", "Active" };
            string[] dietQualities = { "Poor", "Fair", "Good", "Excellent" };
            string[] smokingStatuses = { "Never", "Former", "Current" };
            string[] exerciseFrequencies = { "None", "1-2 days/week", "3-4 days/week", "5+ days/week" };
            string[] stressLevels = { "Low", "Moderate", "High" };
            string[] snackingFrequencies = { "Rarely", "Sometimes", "Often", "Very Often" };
            string[] waterIntakes = { "Less than 4 cups", "4-6 cups", "7-8 cups", "More than 8 cups" };

            for (int i = 0; i < 15; i++)
            {
                string email = $"user{i + 1}@example.com";
                string password = "Password123!";
                
                // 1. Register User
                var (regSuccess, regMsg, userId) = await _authService.RegisterUserAsync(new RegisterViewModel
                {
                    Email = email,
                    Password = password,
                    ConfirmPassword = password
                }, "127.0.0.1");

                if (!regSuccess)
                {
                    results.Add($"Failed to create {email}: {regMsg}");
                    continue;
                }

                // 2. Create Profile
                var firstName = firstNames[i % firstNames.Length];
                var lastName = lastNames[i % lastNames.Length];
                var gender = genders[random.Next(genders.Length)];
                var dob = DateTime.Today.AddYears(-random.Next(20, 75)).AddDays(-random.Next(0, 365));
                var height = (decimal)(150 + random.NextDouble() * 40); // 150-190 cm
                var weight = (decimal)(50 + random.NextDouble() * 70);  // 50-120 kg

                var profile = new UserProfile
                {
                    UserId = userId,
                    FirstName = firstName,
                    LastName = lastName,
                    Gender = gender,
                    DateOfBirth = dob,
                    Height = Math.Round(height, 2),
                    Weight = Math.Round(weight, 2),
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now
                };

                _context.UserProfiles.Add(profile);
                await _context.SaveChangesAsync();

                // 3. Diabetes Assessment
                var diabetesModel = new DiabetesAssessmentViewModel
                {
                    FamilyHistory = random.Next(10) > 7,
                    PhysicalActivityLevel = activityLevels[random.Next(activityLevels.Length)],
                    DietQuality = dietQualities[random.Next(dietQualities.Length)],
                    FastingGlucose = (decimal)(80 + random.NextDouble() * 60),
                    HbA1c = (decimal)(4.5 + random.NextDouble() * 4),
                    FrequentUrination = random.Next(10) > 8,
                    ExcessiveThirst = random.Next(10) > 8,
                    UnexplainedWeightLoss = random.Next(10) > 9,
                    Fatigue = random.Next(10) > 6
                };
                await _diabetesService.AssessRiskAsync(userId, diabetesModel, profile);

                // 4. Cardiovascular Assessment
                var cardioModel = new CardiovascularAssessmentViewModel
                {
                    SmokingStatus = smokingStatuses[random.Next(smokingStatuses.Length)],
                    BloodPressureSystolic = 110 + random.Next(60),
                    BloodPressureDiastolic = 70 + random.Next(40),
                    CholesterolTotal = 150 + random.Next(150),
                    CholesterolHDL = 30 + random.Next(40),
                    CholesterolLDL = 80 + random.Next(100),
                    FamilyHistory = random.Next(10) > 7,
                    ExerciseFrequency = exerciseFrequencies[random.Next(exerciseFrequencies.Length)],
                    ChestPain = random.Next(10) > 8,
                    Shortness = random.Next(10) > 8,
                    StressLevel = stressLevels[random.Next(stressLevels.Length)]
                };
                await _cardiovascularService.AssessRiskAsync(userId, cardioModel, profile);

                // 5. Obesity Assessment
                var obesityModel = new ObesityAssessmentViewModel
                {
                    WaistCircumference = (decimal)(70 + random.NextDouble() * 50),
                    PhysicalActivityLevel = activityLevels[random.Next(activityLevels.Length)],
                    DietaryHabits = dietQualities[random.Next(dietQualities.Length)],
                    MealsPerDay = 2 + random.Next(4),
                    SnackingFrequency = snackingFrequencies[random.Next(snackingFrequencies.Length)],
                    WaterIntake = waterIntakes[random.Next(waterIntakes.Length)],
                    SleepHours = 5 + random.Next(5),
                    StressLevel = stressLevels[random.Next(stressLevels.Length)],
                    EmotionalEating = random.Next(10) > 7
                };
                await _obesityService.AssessRiskAsync(userId, obesityModel, profile);

                results.Add($"Successfully created {email} and all assessments.");
            }

            return string.Join("\n", results);
        }
        public async Task<string> SeedSpecificUserAssessmentsAsync(string email, int countPerType)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            int userId;
            UserProfile profile;

            if (user == null)
            {
                string password = "Password123!";
                var (regSuccess, regMsg, newUserId) = await _authService.RegisterUserAsync(new RegisterViewModel
                {
                    Email = email,
                    Password = password,
                    ConfirmPassword = password
                }, "127.0.0.1");

                if (!regSuccess)
                {
                    return $"Failed to create {email}: {regMsg}";
                }
                userId = newUserId;

                profile = new UserProfile
                {
                    UserId = userId,
                    FirstName = "Abhiraj",
                    LastName = "Manikanta",
                    Gender = "Male",
                    DateOfBirth = DateTime.Today.AddYears(-25),
                    Height = 175,
                    Weight = 75,
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now
                };

                _context.UserProfiles.Add(profile);
                await _context.SaveChangesAsync();
            }
            else
            {
                userId = user.UserId;
                profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId) 
                          ?? new UserProfile { UserId = userId, FirstName = "Existing", LastName = "User" };
            }

            var random = new Random();
            string[] activityLevels = { "Sedentary", "Light", "Moderate", "Active" };
            string[] dietQualities = { "Poor", "Fair", "Good", "Excellent" };
            string[] smokingStatuses = { "Never", "Former", "Current" };
            string[] exerciseFrequencies = { "None", "1-2 days/week", "3-4 days/week", "5+ days/week" };
            string[] stressLevels = { "Low", "Moderate", "High" };
            string[] snackingFrequencies = { "Rarely", "Sometimes", "Often", "Very Often" };
            string[] waterIntakes = { "Less than 4 cups", "4-6 cups", "7-8 cups", "More than 8 cups" };

            for (int i = 0; i < countPerType; i++)
            {
                var assessmentDate = DateTime.Now.AddDays(-i * 7); // Spread over weeks

                // Diabetes Assessment
                var diabetesModel = new DiabetesAssessmentViewModel
                {
                    FamilyHistory = random.Next(10) > 7,
                    PhysicalActivityLevel = activityLevels[random.Next(activityLevels.Length)],
                    DietQuality = dietQualities[random.Next(dietQualities.Length)],
                    FastingGlucose = (decimal)(80 + random.NextDouble() * 60),
                    HbA1c = (decimal)(4.5 + random.NextDouble() * 4),
                    FrequentUrination = random.Next(10) > 8,
                    ExcessiveThirst = random.Next(10) > 8,
                    UnexplainedWeightLoss = random.Next(10) > 9,
                    Fatigue = random.Next(10) > 6
                };
                await _diabetesService.AssessRiskAsync(userId, diabetesModel, profile);
                // Update the date of the last added assessment
                var lastDiabetes = await _context.DiabetesAssessments
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.AssessmentId)
                    .FirstOrDefaultAsync();
                if (lastDiabetes != null) { lastDiabetes.AssessmentDate = assessmentDate; }

                // Cardiovascular Assessment
                var cardioModel = new CardiovascularAssessmentViewModel
                {
                    SmokingStatus = smokingStatuses[random.Next(smokingStatuses.Length)],
                    BloodPressureSystolic = 110 + random.Next(60),
                    BloodPressureDiastolic = 70 + random.Next(40),
                    CholesterolTotal = 150 + random.Next(150),
                    CholesterolHDL = 30 + random.Next(40),
                    CholesterolLDL = 80 + random.Next(100),
                    FamilyHistory = random.Next(10) > 7,
                    ExerciseFrequency = exerciseFrequencies[random.Next(exerciseFrequencies.Length)],
                    ChestPain = random.Next(10) > 8,
                    Shortness = random.Next(10) > 8,
                    StressLevel = stressLevels[random.Next(stressLevels.Length)]
                };
                await _cardiovascularService.AssessRiskAsync(userId, cardioModel, profile);
                var lastCardio = await _context.CardiovascularAssessments
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.AssessmentId)
                    .FirstOrDefaultAsync();
                if (lastCardio != null) { lastCardio.AssessmentDate = assessmentDate; }

                // Obesity Assessment
                var obesityModel = new ObesityAssessmentViewModel
                {
                    WaistCircumference = (decimal)(70 + random.NextDouble() * 50),
                    PhysicalActivityLevel = activityLevels[random.Next(activityLevels.Length)],
                    DietaryHabits = dietQualities[random.Next(dietQualities.Length)],
                    MealsPerDay = 2 + random.Next(4),
                    SnackingFrequency = snackingFrequencies[random.Next(snackingFrequencies.Length)],
                    WaterIntake = waterIntakes[random.Next(waterIntakes.Length)],
                    SleepHours = 5 + random.Next(5),
                    StressLevel = stressLevels[random.Next(stressLevels.Length)],
                    EmotionalEating = random.Next(10) > 7
                };
                await _obesityService.AssessRiskAsync(userId, obesityModel, profile);
                var lastObesity = await _context.ObesityAssessments
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.AssessmentId)
                    .FirstOrDefaultAsync();
                if (lastObesity != null) { lastObesity.AssessmentDate = assessmentDate; }
            }

            await _context.SaveChangesAsync();
            return $"Successfully added {countPerType} assessments for each type for {email}.";
        }
    }
}
