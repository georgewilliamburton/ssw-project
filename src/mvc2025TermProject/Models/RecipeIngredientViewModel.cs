using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    public class RecipeIngredientIndexViewModel
    {
        public int? RecipeID {  get; set; }

        public virtual Recipe? Recipe { get; set; }

        public int? IngredientID {  get; set; }

        public virtual Ingredient? Ingredient { get; set; }

        public decimal? Amount { get; set; }

        public string? Unit { get; set; }
    }

    public class RecipeIngredientCreateViewModel
    {
        public int? RecipeID { get; set; }

        public Recipe? CurrentRecipe { get; set; }

        [Required]
        [Display(Name = "Ingredient")]
        public int? IngredientID { get; set; }

        [Required]
        [Display(Name = "Amount")]
        [Range(0.01, 10000, ErrorMessage = "Amount must be greater than 0")]
        public decimal? Amount { get; set; }
        
        public string? Unit { get; set; } 
    }
    public class IngredientSelectionViewModel
    {
        public int? IngredientID { get; set; }
        public string? IngredientName { get; set; }
        public bool IsSelected { get; set; }
        
        [Display(Name = "Amount")]
        [Range(0.01, 10000, ErrorMessage = "Amount must be greater than 0")]
        public decimal? Amount { get; set; }

        [Display(Name = "Unit")]
        public string? Unit { get; set; }
    }
}
