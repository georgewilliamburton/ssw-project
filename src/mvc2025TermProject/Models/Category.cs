using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    public enum CategoryStatus
    {
        Pending,
        Approved,
        ApprovedPendingChange
    }
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Display(Name = "Category Name")]
        public string? ApprovedCategoryName { get; set; }

        [Display(Name = "(Pending) Category Name")]
        public string? PendingCategoryName { get; set; }

        [Display(Name = "Description")]
        public string? ApprovedDescription { get; set; }

        [Display(Name = "(Pending) Description")]
        public string? PendingDescription { get; set; }
        public virtual ICollection<Recipe>? Recipes { get; set; }
        public string? OwnerId { get; set; } // Foreign Key
        public virtual ApplicationUser? Owner { get; set; } // Navigation Property

        [NotMapped]
        [Display(Name = "Status")]
        public CategoryStatus Status { get; set; } = CategoryStatus.Pending;
    }
}
