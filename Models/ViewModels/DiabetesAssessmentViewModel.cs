using System.ComponentModel.DataAnnotations;

namespace HealthRecommendationProject.Models.ViewModels
{
    public class DiabetesAssessmentViewModel
    {
        [Display(Name = "Does anyone in your immediate family (parents, siblings) have diabetes?")]
        [Required(ErrorMessage = "Please answer the family history question")]
        public bool FamilyHistory { get; set; }

        [Required(ErrorMessage = "Please select your physical activity level")]
        [Display(Name = "How would you describe your physical activity level?")]
        public string PhysicalActivityLevel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select your diet quality")]
        [Display(Name = "How would you rate the quality of your diet?")]
        public string DietQuality { get; set; } = string.Empty;

        [Range(20, 1000, ErrorMessage = "Fasting glucose must be between 20 and 1000 mg/dL")]
        [Display(Name = "If you know your fasting blood glucose level, please enter it (mg/dL) - Optional")]
        public decimal? FastingGlucose { get; set; }

        [Range(2, 25, ErrorMessage = "HbA1c must be between 2 and 25%")]
        [Display(Name = "If you know your HbA1c level, please enter it (%) - Optional")]
        public decimal? HbA1c { get; set; }

        [Display(Name = "Do you experience frequent urination?")]
        public bool FrequentUrination { get; set; }

        [Display(Name = "Do you experience excessive thirst?")]
        public bool ExcessiveThirst { get; set; }

        [Display(Name = "Have you experienced unexplained weight loss recently?")]
        public bool UnexplainedWeightLoss { get; set; }

        [Display(Name = "Do you often feel tired or fatigued?")]
        public bool Fatigue { get; set; }
    }
}
