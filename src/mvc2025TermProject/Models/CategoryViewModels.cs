    using System.ComponentModel.DataAnnotations;

    namespace mvc2025TermProject.Models
    {
        public class CategoryCreateViewModel
        {
            [Required]
            [Display(Name = "Category Name")]
            public string? CategoryName { get; set; }

            [Display(Name = "Category Description")]
            public string? CategoryDescription { get; set; }
        }

        public class CategoryDeleteViewModel
        {
        }

        public class CategoryDetailsViewModel
        {
        }

        //public class CategoryEditViewModel
        //{
        //    public int CategoryID { get; set; }

        //    [Required]
        //    [Display(Name = "Category Name")]
        //    public string? CategoryName { get; set; }

        //    [Display(Name = "Category Description")]
        //    public string? CategoryDescription { get; set; }

        //    [Display(Name = "Approval Status")]
        //    public bool IsApproved { get; set; }

        //}

        public class CategoryIndexViewModel
        {
            public int CategoryID { get; set; }

            [Display(Name = "Category")]
            public string? CategoryName { get; set; }

            [Display(Name = "Description")]
            public string? CategoryDescription { get; set; }

            [Display(Name = "Approved")]
            public bool IsApproved { get; set; } = false;
        }
    }


