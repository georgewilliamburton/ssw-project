using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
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

        [Display(Name = "Is Approved?")]
        public bool? IsApproved { get; set; } = false;

        public virtual ICollection<Recipe>? Recipes { get; set; }

    }
}
