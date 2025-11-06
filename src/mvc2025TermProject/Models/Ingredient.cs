using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    public class Ingredient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [Display(Name = "Ingredient Name")]
        public string? IngredientName { get; set; }

        [Required]
        [Display(Name = "Ingredient Type")]
        public string? IngredientType { get; set; }

        [Display(Name = "Is Approved?")]
        public bool? IsApproved { get; set; } = false;

        public virtual ICollection<RecipeIngredient>? Recipes { get; set; }

    }
}
