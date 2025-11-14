using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    public enum IngredientStatus
    {
        Pending,
        Approved,
        ApprovedPendingChange
    }

    public class Ingredient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Display(Name = "Ingredient Name")]
        public string? ApprovedIngredientName { get; set; }

        [Display(Name = "Ingredient Type")]
        public string? ApprovedIngredientType { get; set; }

        [Display(Name = "(Pending) Ingredient Name")]
        public string? PendingIngredientName { get; set; }

        [Display(Name = "(Pending) Ingredient Type")]
        public string? PendingIngredientType { get; set; }

        [Display(Name = "Status")]
        public IngredientStatus Status { get; set; } = IngredientStatus.Pending;
        public virtual ICollection<RecipeIngredient>? Recipes { get; set; }
        public string? OwnerId { get; set; } // Foreign Key
        public virtual IdentityUser? Owner { get; set; } // Navigation Property

    }
}
