using System.ComponentModel.DataAnnotations;

namespace HealthRecommendationProject.Models.ViewModels
{
    public class ObesityAssessmentViewModel
    {
        [Range(30, 250, ErrorMessage = "Waist circumference must be between 30 and 250 cm")]
        [Display(Name = "If you know your waist circumference, please enter it (cm) - Optional")]
        public decimal? WaistCircumference { get; set; }

        [Required(ErrorMessage = "Please select your physical activity level")]
        [Display(Name = "How would you describe your physical activity level?")]
        public string PhysicalActivityLevel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please rate your dietary habits")]
        [Display(Name = "How would you rate your overall dietary habits?")]
        public string DietaryHabits { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the number of meals per day")]
        [Range(1, 10, ErrorMessage = "Meals per day must be between 1 and 10")]
        [Display(Name = "How many meals do you typically eat per day?")]
        public int MealsPerDay { get; set; }

        [Required(ErrorMessage = "Please select your snacking frequency")]
        [Display(Name = "How often do you snack between meals?")]
        public string SnackingFrequency { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select your water intake")]
        [Display(Name = "How much water do you drink per day?")]
        public string WaterIntake { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your average sleep hours")]
        [Range(1, 24, ErrorMessage = "Sleep hours must be between 1 and 24")]
        [Display(Name = "How many hours of sleep do you get on average per night?")]
        public decimal SleepHours { get; set; }

        [Required(ErrorMessage = "Please select your stress level")]
        [Display(Name = "How would you rate your overall stress level?")]
        public string StressLevel { get; set; } = string.Empty;

        [Display(Name = "Do you tend to eat when you're stressed or emotional?")]
        public bool EmotionalEating { get; set; }
    }
}
