using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    public enum RecipeStatus
    {
        Draft,
        Private,
        Public,
        Unlisted
    }

    public class Recipe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [Display(Name = "Recipe Name")]
        public string? RecipeName { get; set; }

        [Display(Name = "Category")]
        public int? CategoryID { get; set; }

        public virtual Category? Category { get; set; }

        public string? OwnerId { get; set; } // Foreign Key
        public virtual ApplicationUser? Owner { get; set; } // Navigation Property

        [Required]
        public string? Instructions { get; set; }

        public string? Tips { get; set; }

        [Display(Name = "Number of Serving")]
        public int? Serving { get; set; }

        [Display(Name = "Preparation Time (minutes)")]
        public int? PreparationTime { get; set; }

        [Display(Name = "Cooking Time (minutes)")]
        public int? CookingTime { get; set; }

        [Display(Name = "Temperature (F)")]
        public double? Temperature { get; set; }

        [Display(Name = "Nutrition Information")]
        public string? NutritionInformation {  get; set; }

        [Display(Name = "Special Equipment")]
        public string? Equipment { get; set; }

        [Display(Name = "Links")]
        public string? Links { get; set; }

        [Display(Name = "Created On")]
        [DataType(DataType.Date)]
        public DateTime? CreationDate { get; set; }

        public RecipeStatus? Status { get; set; } = RecipeStatus.Draft;

        public virtual ICollection<RecipeIngredient>? Ingredients { get; set; }

        public virtual ICollection<RecipeImage>? Images { get; set; }


    }
}
