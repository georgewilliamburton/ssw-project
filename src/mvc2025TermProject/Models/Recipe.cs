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

        [Display(Name = "Preparation Time")]
        public int? PreparationTime { get; set; }

        [Display(Name = "Cooking Time")]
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

        [NotMapped]
        public string? PrepTimeHoursMins
        {
            get
            {
                if (!PreparationTime.HasValue)
                {
                    return string.Empty;
                }
                int hours = PreparationTime.Value / 60;
                int mins = PreparationTime.Value % 60;
                if (hours == 0)
                {
                    return $"{mins} min";
                }
                else if (mins == 0)
                {
                    return $"{hours} hr";
                }
                else
                {
                    return $"{hours} hr {mins} min";
                }
            }
        }

        [NotMapped]
        public string? CookTimeHoursMins
        {
            get
            {
                if (!CookingTime.HasValue)
                {
                    return string.Empty;
                }
                int hours = CookingTime.Value / 60;
                int mins = CookingTime.Value % 60;
                if (hours == 0)
                {
                    return $"{mins} min";
                }
                else if (mins == 0)
                {
                    return $"{hours} hr";
                }
                else
                {
                    return $"{hours} hr {mins} min";
                }
            }
        }


    }
}
