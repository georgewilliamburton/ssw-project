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
            public string? CategoryName { get; set; }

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

            [Display(Name = "Image")]
            public string? Image { get; set; }

            [Display(Name = "Recipe Status")]
            public string? RecipeStatus { get; set; }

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

            [Display(Name = "Recipe Status")]
            public string? RecipeStatus { get; set; }

        }

        public class RecipeIndexViewModel
        {

            public int? RecipeID { get; set; }
            public string? RecipeAuthor { get; set; }
            public string? CategoryName { get; set; }
            public string? RecipeStatus { get; set; }
            public string? RecipeName { get; set; }
            public string? Instructions { get; set; }
            public string? Tips { get; set; }
            public int? Servings { get; set; }
            public int? PrepTimeMinutes { get; set; }
            public int? CookTimeMinutes { get; set; }
            public int? TotalCookTimeMinutes { get; set; }
            public string? Image { get; set; }
            public bool? ImageApproved { get; set; }
            public DateTime CreationDate { get; set; }

        }


    }


