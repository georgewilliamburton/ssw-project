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

        public double? Amount { get; set; }

        public string? Unit { get; set; }
    }

    public class RecipeIngredientCreateViewModel
    {

        public double? Amount { get; set; }

        public string? UnitName { get; set; } 
    }
   
}
