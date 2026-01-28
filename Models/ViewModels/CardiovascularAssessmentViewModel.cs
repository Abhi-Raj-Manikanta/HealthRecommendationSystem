using System.ComponentModel.DataAnnotations;

namespace HealthRecommendationProject.Models.ViewModels
{
    public class CardiovascularAssessmentViewModel
    {
        [Required(ErrorMessage = "Please select your smoking status")]
        [Display(Name = "What is your smoking status?")]
        public string SmokingStatus { get; set; } = string.Empty;

        [Range(50, 300, ErrorMessage = "Systolic blood pressure must be between 50 and 300 mmHg")]
        [Display(Name = "If you know your systolic blood pressure (top number), please enter it (mmHg) - Optional")]
        public int? BloodPressureSystolic { get; set; }

        [Range(30, 200, ErrorMessage = "Diastolic blood pressure must be between 30 and 200 mmHg")]
        [Display(Name = "If you know your diastolic blood pressure (bottom number), please enter it (mmHg) - Optional")]
        public int? BloodPressureDiastolic { get; set; }

        [Range(50, 600, ErrorMessage = "Total cholesterol must be between 50 and 600 mg/dL")]
        [Display(Name = "If you know your total cholesterol level, please enter it (mg/dL) - Optional")]
        public decimal? CholesterolTotal { get; set; }

        [Range(5, 150, ErrorMessage = "HDL cholesterol must be between 5 and 150 mg/dL")]
        [Display(Name = "If you know your HDL (good) cholesterol level, please enter it (mg/dL) - Optional")]
        public decimal? CholesterolHDL { get; set; }

        [Range(5, 400, ErrorMessage = "LDL cholesterol must be between 5 and 400 mg/dL")]
        [Display(Name = "If you know your LDL (bad) cholesterol level, please enter it (mg/dL) - Optional")]
        public decimal? CholesterolLDL { get; set; }

        [Required(ErrorMessage = "Please answer the family history question")]
        [Display(Name = "Does anyone in your immediate family have a history of heart disease?")]
        public bool FamilyHistory { get; set; }

        [Required(ErrorMessage = "Please select your exercise frequency")]
        [Display(Name = "How often do you exercise per week?")]
        public string ExerciseFrequency { get; set; } = string.Empty;

        [Display(Name = "Do you experience chest pain or discomfort?")]
        public bool ChestPain { get; set; }

        [Display(Name = "Do you experience shortness of breath during normal activities?")]
        public bool Shortness { get; set; }

        [Required(ErrorMessage = "Please select your stress level")]
        [Display(Name = "How would you rate your overall stress level?")]
        public string StressLevel { get; set; } = string.Empty;
    }
}
