using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace mvc2025TermProject.Models
{
    public class CategoryCreateViewModel
    {
        [Required]
        [Display(Name = "Category Name")]
        public string? CategoryName { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }
    }

    public class CategoryEditViewModel
    {
        public int ID { get; set; }

        [Display(Name = "Category Name")]
        public string? ApprovedCategoryName { get; set; }

        [Display(Name = "Description")]
        public string? ApprovedDescription { get; set; }

        

        [Display(Name = "(Pending) Category Name")]
        public string? PendingCategoryName { get; set; }

        [Display(Name = "(Pending) Description")]
        public string? PendingDescription { get; set; }

        [Display(Name = "Status")]
        public CategoryStatus? Status { get; set; }

        
        [Display(Name = "Author")]
        public string? OwnerID { get; set; }
        public virtual ApplicationUser? Owner { get; set; }
    }

    public class CategoryIndexViewModel
    {
        public int ID { get; set; }

        [Display(Name = "Category Name")]
        public string? DisplayCategoryName { get; set; }

        [Display(Name = "Description")]
        public string? DisplayDescription { get; set; }

        [Display(Name = "Status")]
        public CategoryStatus? Status { get; set; }

        [Display(Name = "Author")]
        public string? OwnerID { get; set; }
        public virtual ApplicationUser? Owner { get; set; }
    }

    public class CategoryDeleteViewModel
    {
    }

    public class CategoryDetailsViewModel
    {
        public int ID { get; set; }

        [Display(Name = "Category Name: ")]
        public string? ApprovedCategoryName { get; set; }

        [Display(Name = "Description: ")]
        public string? ApprovedDescription { get; set; }

        [Display(Name = "Category Name (Pending): ")]
        public string? PendingCategoryName { get; set; }

        [Display(Name = "Description (Pending):")]
        public string? PendingDescription { get; set; }

        [Display(Name = "Status")]
        public CategoryStatus? Status { get; set; }

        [Display(Name = "Author")]
        public string? OwnerID { get; set; }
        public virtual ApplicationUser? Owner { get; set; }
    }
}


