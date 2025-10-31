using System.ComponentModel.DataAnnotations;

namespace mvc2025TermProject.Models
{
    public class RecipeCreateViewModel
    {
        [Required]
        [Display(Name = "Recipe Name")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Recipe names must be between 2-50 characters")]
        public string? FirstName { get; set; }

        [Display(Name = "Category")]
        public int? CategoryID { get; set; }



    }

    public class RecipeDeleteViewModel
    {
    }

    public class RecipeDetailsViewModel
    {
    }

    public class RecipeEditViewModel
    {

    }

    public class RecipeIndexViewModel
    {

    }


}
