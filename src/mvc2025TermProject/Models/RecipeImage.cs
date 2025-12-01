using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    public enum ImageStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class RecipeImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        public string? FileName { get; set; }

        [Required]
        public string? FilePath { get; set; }

        [Required]
        public string? FileType { get; set; }

        [Required]
        public int? FileSize { get; set; }

        public string? Description { get; set; }

        public string? AltText { get; set; }

        public int? RecipeID { get; set; }
        public virtual Recipe? Recipe { get; set;  }

        [Display(Name = "Uploaded On")]
        [DataType(DataType.DateTime)]
        public DateTime? UploadDateTime { get; set; }

        [Display(Name = "Status")]
        public ImageStatus ImageStatus { get; set; }

        public string? OwnerEmail { get; set; }

        public bool? IsMainImage { get; set; }
    }

}
