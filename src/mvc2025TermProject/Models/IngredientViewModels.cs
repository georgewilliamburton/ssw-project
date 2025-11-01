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

        public class IngredientDeleteViewModel
        {
        }

        public class IngredientDetailsViewModel
        {
        }

        public class IngredientEditViewModel
        {
            public int IngredientID { get; set; }

            [Required]
            [Display(Name = "Ingredient Name")]
            public string? IngredientName { get; set; }

            [Required]
            [Display(Name = "Ingredient Type")]
            public string? IngredientType { get; set; }

            [Display(Name = "Approved")]
            public bool IsApproved { get; set; }
        }

        public class IngredientIndexViewModel
        {
            public int IngredientID { get; set; }
            public string IngredientName { get; set; }
            public string? Description { get; set; }
            public bool IsApproved { get; set; }
        }
    }


