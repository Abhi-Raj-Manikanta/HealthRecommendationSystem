using System.ComponentModel.DataAnnotations;

namespace HealthRecommendationProject.Models.ViewModels
{
    public class UserProfileViewModel
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender")]
        public string Gender { get; set; } = string.Empty;

        [Range(50, 300, ErrorMessage = "Height must be between 50 and 300 cm")]
        [Display(Name = "Height (cm)")]
        public decimal? Height { get; set; }

        [Range(20, 500, ErrorMessage = "Weight must be between 20 and 500 kg")]
        [Display(Name = "Weight (kg)")]
        public decimal? Weight { get; set; }
    }
}
