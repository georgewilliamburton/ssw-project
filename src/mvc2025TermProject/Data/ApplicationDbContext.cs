using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using mvc2025TermProject.Models;

namespace mvc2025TermProject.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Recipe> Recipes { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Ingredient> Ingredients { get; set; }

        public DbSet<RecipeIngredient> RecipeIngredients { get; set; }

        public DbSet<RecipeImage> RecipeImages { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Recipe>().ToTable("RecipeList");
            builder.Entity<Category>().ToTable("CategoryList");
            builder.Entity<Ingredient>().ToTable("IngredientList");
            builder.Entity<RecipeImage>().ToTable("ImagesList");

            builder.Entity<Category>()
                .HasMany(r => r.Recipes)
                .WithOne(c => c.Category)
                .HasForeignKey(c => c.CategoryID)
                .HasConstraintName("FK_Recipe_CategoryID");

            builder.Entity<Recipe>()
                .HasMany(r => r.Ingredients)
                .WithOne(re => re.Recipe)
                .HasForeignKey(re => re.RecipeID)
                .HasConstraintName("FK_RecipeIngredient_RecipeID");

            builder.Entity<Ingredient>()
                .HasMany(i => i.Recipes)
                .WithOne(re => re.Ingredient)
                .HasForeignKey(re => re.IngredientID)
                .HasConstraintName("FK_RecipeIngredient_IngredientID");

            builder.Entity<RecipeIngredient>()
                .ToTable("RecipeIngredient")
                .HasKey(en => new { en.RecipeID, en.IngredientID });

            builder.Entity<RecipeImage>()
                .HasOne(r => r.Recipe)
                .WithMany(i => i.Images)
                .HasForeignKey(re => re.RecipeID)
                .HasConstraintName("FK_RecipeImage_RecipeID");

        }
    }
}
