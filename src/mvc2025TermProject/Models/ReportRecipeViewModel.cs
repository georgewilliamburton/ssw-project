using System.ComponentModel.DataAnnotations;

namespace mvc2025TermProject.Models
{
    public class ReportRecipeViewModel
    {
        public int? RecipeID { get; set; }

        [Required]
        [Display(Name = "Reason for Report:")]
        [StringLength(350, MinimumLength = 3, ErrorMessage = "Report must be between 3-350 characters")]
        public string? Reason { get; set; }

        [Required]
        [Display(Name = "First and Last Name:")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3-50 characters")]
        public string? FullName  { get; set; }

        [Required]
        [Display(Name = "Email Address:")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Email must be between 6-50 characters")]
        public string? Email { get; set; }

        public string? URL { get; set; }

    }
}
