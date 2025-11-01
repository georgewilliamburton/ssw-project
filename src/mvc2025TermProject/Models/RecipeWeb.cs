using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc2025TermProject.Models
{
    //public enum RecipeStatus
    //{
    //    Draft,
    //    Private,
    //    Public,
    //    Unlisted
    //}

    //public class Recipe
    //{
    //    [Key]
    //    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //    public int ID { get; set; }

    //    [Required]
    //    [Display(Name = "Recipe Name")]
    //    public string? RecipeName {  get; set; }

    //    [Display(Name = "Category")]
    //    public int? CategoryID { get; set; }

    //    public virtual Category? Category { get; set; }

    //    //[Display(Name = "Ingredient")]
    //    //public int? IngredientID { get; set; }

    //    //public virtual Ingredient? Ingredient { get; set; }

    //    [Required]
    //    public string? Instructions { get; set; }

    //    public string? Tips { get; set; }

    //    //public string? Images { get; set; }

    //    [Display(Name = "Number of Serving")]
    //    public int? Serving {  get; set; }

    //    //[DataType(DataType.Duration)]
    //    //public TimeSpan? PreparationTime { get; set; }

    //    [Display(Name = "Preparation Time")]
    //    public int? PreparationTime { get; set; }

    //    //[DataType(DataType.Duration)]
    //    //public TimeSpan? CookingTime {  get; set; }

    //    [Display(Name = "Cooking Time")]
    //    public int? CookingTime {  get; set; }

    //    public double? Temperature { get; set; }


    //    [Display(Name = "Created On")]
    //    [DataType(DataType.Date)]
    //    public DateTime? CreationDate { get; set; }

    //    public RecipeStatus? Status { get; set; } = RecipeStatus.Draft;

    //}

    //public class Category
    //{
    //    [Key]
    //    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //    public int ID { get; set; }

    //    [Required]
    //    [Display(Name = "Category Name")]
    //    public string? CategoryName { get; set; }

    //    [Display(Name = "Description")]
    //    public string? CategoryDescription { get; set; }

    //    public bool? IsApproved {  get; set; } = false;

    //    public virtual ICollection<Recipe>? Recipes { get; set; }

    //}

    //public class Ingredient
    //{
    //    [Key]
    //    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //    public int ID { get; set; }

    //    [Required]
    //    [Display(Name = "Ingredient Name")]
    //    public string? IngredientName { get; set; }

    //    [Required]
    //    [Display(Name = "Ingredient Type")]
    //    public string? IngredientType { get; set; }

    //    public bool? IsApproved { get; set; } = false;

        //public virtual ICollection<Recipe>? Recipes { get; set; }

    //}

    //public class RecipeIngredient
    //{
    //    [Display(Name = "Recipe")]
    //    public int? RecipeID { get; set; }
    //    public virtual Recipe? Recipe { get; set; }

    //    [Display(Name = "Ingredient")]
    //    public int? IngredientID { get; set; }
    //    public virtual Ingredient? Ingredient { get; set; }

    //    public int? Amount { get; set; }

    //    public string? Unit { get; set; }
       
    //}

}
