using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string? FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string? LastName { get; set; }

        [Display(Name = "Middle Name")]
        [StringLength(50)]
        public string? MiddleName { get; set; }

        [Required]
        [Display(Name = "Street Address")]
        [StringLength(100)]
        public string? StreetAddress { get; set; }

        [Required]
        [Display(Name = "Municipality")]
        [StringLength(100)]
        public string? Municipality { get; set; }

        [Required]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
    }
}
