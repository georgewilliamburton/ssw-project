using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace mvc2025TermProject.Models
{
    public class RecipeCreateViewModel
    {
        [Required]
        [Display(Name = "Recipe Name")]
        public string? RecipeName { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int? CategoryID { get; set; }

        public string? OwnerID { get; set; }
        public virtual ApplicationUser? Owner { get; set; }

        [Required]
        [Display(Name = "Instructions")]
        [DataType(DataType.MultilineText)]
        public string? Instructions { get; set; }

        [Display(Name = "Recipe Tips")]
        public string? Tips { get; set; }

        [Display(Name = "Number of Servings")]
        [Range(1, 10000, ErrorMessage = "Servings must be between 1 and 10,000")]
        public int? Servings { get; set; }

        [Display(Name = "Preparation Time (mins)")]
        [Range(0, 129600, ErrorMessage = "Preparation Time must be between 0 and 129,600 minutes (3-Months)")]
        public int? PrepTimeMinutes { get; set; }

        [Display(Name = "Cooking Time (mins)")]
        [Range(0, 4320, ErrorMessage = "Cooking Time must be between 0 and 4320 minutes (3-Days)")]
        public int? CookTimeMinutes { get; set; }

        [Display(Name = "Temperature(°F)")]
        [Range(1, 1000, ErrorMessage = "Temperature(°F) must be between 0 and 1000")]
        public double? Temperature { get; set; }

        //[Display(Name = "Image")]
        //public string? Image { get; set; }
        public virtual ICollection<RecipeIngredient>? Ingredients { get; set; }
    }

    public class RecipeEditViewModel
    {

        public int? RecipeID { get; set; }

        [Required]
        [Display(Name = "Recipe Name")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Recipe name must be between 2-50 characters")]
        public string? RecipeName { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int? CategoryID { get; set; }

        [Required]
        [Display(Name = "Instructions")]
        public string? Instructions { get; set; }

        [Display(Name = "Recipe Tips")]
        public string? Tips { get; set; }

        [Display(Name = "Number of Servings")]
        [Range(1, 25, ErrorMessage = "Servings must be between 1 and 25")]
        public int? Serving { get; set; }

        [Display(Name = "Preparation Time (minutes)")]
        [Range(1, 720, ErrorMessage = "Preparation time must be between 1 and 720 minutes")]
        public int? PreparationTime { get; set; }

        [Display(Name = "Cooking Time (minutes)")]
        [Range(1, 720, ErrorMessage = "Cooking time must be between 0 and 720 minutes")]
        public int? CookingTime { get; set; }

        [Display(Name = "Temperature")]
        public double? Temperature { get; set; }

        public string? OwnerID { get; set; }

        [Display(Name = "Ingredients")]
        public virtual ICollection<RecipeIngredient>? Ingredients { get; set; }

        //[Display(Name = "Image")]
        //public string? Image { get; set; }

        [Display(Name = "Recipe Status")]
        public RecipeStatus? RecipeStatus { get; set; }

    }

    public class RecipeShareViewModel
    {
        public int? RecipeID { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string? Email { get; set; }

        [Display(Name = "Subject")]
        [StringLength(200)]
        public string? Subject { get; set; }

        [Display(Name = "Message")]
        [DataType(DataType.MultilineText)]
        public string? Message { get; set; }
    }

    public class RecipeReportViewModel
    {
        public int RecipeID { get; set; }
        public string? RecipeName { get; set; }

        [Required]
        public string? ReporterName { get; set; }

        [Required]
        public string? ReporterEmail { get; set; }

        [Required]
        public string? Reason { get; set; } 
    }

    public class RecipeAddEditViewModel
    {
        public int? RecipeID { get; set; }
        [Required]
        [Display(Name = "Recipe Name")]
        public string? RecipeName { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int? CategoryID { get; set; }

        public string? OwnerID { get; set; }
        public virtual ApplicationUser? Owner { get; set; }

        [Required]
        [Display(Name = "Instructions")]
        [DataType(DataType.MultilineText)]
        public string? Instructions { get; set; }

        [Display(Name = "Recipe Tips")]
        public string? Tips { get; set; }

        [Display(Name = "Number of Servings")]
        [Range(1, 10000, ErrorMessage = "Servings must be between 1 and 10,000")]
        public int? Servings { get; set; }

        [Display(Name = "Preparation Time (mins)")]
        [Range(0, 129600, ErrorMessage = "Preparation Time must be between 0 and 129,600 minutes (3-Months)")]
        public int? PrepTimeMinutes { get; set; }

        [Display(Name = "Cooking Time (mins)")]
        [Range(0, 4320, ErrorMessage = "Cooking Time must be between 0 and 4320 minutes (3-Days)")]
        public int? CookTimeMinutes { get; set; }

        [Display(Name = "Temperature(°F)")]
        [Range(1, 1000, ErrorMessage = "Temperature(°F) must be between 0 and 1000")]
        public double? Temperature { get; set; }

        //[Display(Name = "Image")]
        //public string? Image { get; set; }
        [Display(Name = "Recipe Status")]
        public RecipeStatus? Status { get; set; }
        public List<IngredientSelectionViewModel>? IngredientList { get; set; }
    }
}
