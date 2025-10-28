using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    public class Recipe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [Display(Name = "Recipe Name")]
        public string? RecipeName {  get; set; }

        [Display(Name = "Category")]
        public int? CategoryID { get; set; }

        public virtual Category? Category { get; set; }

        [Display(Name = "Ingredient")]
        public int? IngredientID { get; set; }

        public virtual Ingredient? Ingredient { get; set; }

        [Required]
        public string? Instructions { get; set; }

        public string? Tips { get; set; }

        public string? Images { get; set; }

        [Display(Name = "Number of Serving")]
        public int? Serving {  get; set; }

        [DataType(DataType.Duration)]
        [Display(Name = "Preparation Time")]
        public TimeSpan? PreparationTime { get; set; }

        [DataType(DataType.Duration)]
        [Display(Name = "Cooking Time")]
        public TimeSpan? CookingTime {  get; set; }

    }

    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [Display(Name = "Category Name")]
        public string? CategoryName { get; set; }

        [Display(Name = "Description")]
        public string? CategoryDescription { get; set; }

        public virtual ICollection<Recipe>? Recipes { get; set; }

    }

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

        public virtual ICollection<Recipe>? Recipes { get; set; }

    }

}
