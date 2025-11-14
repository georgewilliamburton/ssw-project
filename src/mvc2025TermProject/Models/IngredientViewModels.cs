using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace mvc2025TermProject.Models
{
    public class IngredientCreateViewModel
    {
        [Required]
        [Display(Name = "Ingredient Name")]
        public string? IngredientName { get; set; }

        [Required]
        [Display(Name = "Ingredient Type")]
        public string? IngredientType { get; set; }
    }

    public class IngredientEditViewModel
    {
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
        public IngredientStatus? Status { get; set; }
        
        public string? OwnerID { get; set; }

        [Display(Name = "Author")]
        public virtual IdentityUser? Owner { get; set; }
    }

    public class IngredientIndexViewModel
    {
        public int ID { get; set; }

        [Display(Name = "Ingredient Name")]
        public string? DisplayIngredientName { get; set; }

        [Display(Name = "Ingredient Type")]
        public string? DisplayIngredientType { get; set; }

        [Display(Name = "Status")]
        public IngredientStatus? Status { get; set; }
    }
    public class IngredientDeleteViewModel
    {
    }

    public class IngredientDetailsViewModel
    {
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
        public IngredientStatus? Status { get; set; }
    }
}


