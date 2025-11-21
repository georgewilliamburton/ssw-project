using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace mvc2025TermProject.Models
{
    public class RecipeIngredient
    {
        [Display(Name = "Recipe")]
        public int? RecipeID { get; set; }
        public virtual Recipe? Recipe { get; set; }

        [Display(Name = "Ingredient")]
        public int? IngredientID { get; set; }
        public virtual Ingredient? Ingredient { get; set; }

        [Precision(5, 2)]
        public decimal? Amount { get; set; }

        public string? Unit { get; set; }

    }
}
