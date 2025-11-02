using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace mvc2025TermProject.Models
{

    //listing the recipe, creating and details
    //create recipes when viewing recipe make sure there is no image and just pending approval for image
    //manage categories, edit
    //For the recipe, the user should not enter date and status, In the category and Ingredient, the IsApproval
    //is not enter by the user also. I don't really know for the ID though

    public class RecipeCreateViewModel
    {
        [Required]
        [Display(Name = "Recipe Name")]
        public string? RecipeName { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int? CategoryID { get; set; }

        public string? OwnerID { get; set; } // Foreign Key
        public virtual IdentityUser? Owner { get; set; }

        [Required]
        [Display(Name = "Instructions")]
        public string? Instructions { get; set; }

        [Display(Name = "Recipe Tips")]
        public string? Tips { get; set; }

        [Display(Name = "Number of Servings")]
        public int? Servings { get; set; }

        [Display(Name = "Preparation Time (minutes)")]
        public int? PrepTimeMinutes { get; set; }

        [Display(Name = "Cooking Time (minutes)")]
        public int? CookingTime { get; set; }

        [Display(Name = "Temperature")]
        public double? Temperature { get; set; }

        [Display(Name = "Image")]
        public string? Image { get; set; }

        //[Display(Name = "Recipe Status")]
        //public string? RecipeStatus { get; set; }

    }

    public class RecipeDeleteViewModel
    {
    }

    public class RecipeDetailsViewModel
    {
    }

    public class RecipeEditViewModel
    {

        public int RecipeID { get; set; }

        [Required]
        [Display(Name = "Recipe Name")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Recipe name must be between 2-50 characters")]
        public string? RecipeName { get; set; }

        [Required]
        [Display(Name = "Instructions")]
        public string? Instructions { get; set; }

        [Display(Name = "Recipe Tips")]
        public string? Tips { get; set; }

        [Display(Name = "Number of Servings")]
        [Range(1, 25, ErrorMessage = "Servings must be between 1 and 25")]
        public int? Servings { get; set; }

        [Display(Name = "Preparation Time (minutes)")]
        [Range(1, 720, ErrorMessage = "Preparation time must be between 1 and 720 minutes")]
        public int? PrepTimeMinutes { get; set; }

        [Display(Name = "Cooking Time (minutes)")]
        [Range(1, 720, ErrorMessage = "Cooking time must be between 0 and 720 minutes")]
        public int? CookingTime { get; set; }

        [Display(Name = "Image")]
        public string? Image { get; set; }

        //[Display(Name = "Recipe Status")]
        //public string? RecipeStatus { get; set; }

    }

    public class RecipeIndexViewModel
    {

        public int? RecipeID { get; set; }

        [Display(Name = "Recipe Name")]
        public string? RecipeName { get; set; }

        //[Display(Name = "Owner")]
        //public string? RecipeAuthor { get; set; }

        //public string? OwnerId { get; set; } // Foreign Key
        public virtual IdentityUser? Owner { get; set; } // Navigation Property

        [Display(Name = "Category")]
        public string? CategoryName { get; set; }
        public virtual Category? Category { get; set; }

        [Display(Name = "Instructions")]
        public string? Instructions { get; set; }

        [Display(Name = "Cooking Tips")]
        public string? Tips { get; set; }

        public int? Servings { get; set; }

        [Display(Name = "Preparation Time (minutes)")]
        public int? PrepTimeMinutes { get; set; }

        [Display(Name = "Cooking Time (minutes)")]
        public int? CookTimeMinutes { get; set; }

        [Display(Name = "Temperature")]
        public double? Temperature {get; set;}

        [Display(Name = "Image")]
        public string? Image { get; set; }

        [Display(Name = "Image Approval")]
        public bool? ImageApproved { get; set; }

        [Display(Name = "Creation Date")]
        public DateTime? CreationDate { get; set; }

        [Display(Name = "Status")]
        public string? RecipeStatus { get; set; }
    }


}


