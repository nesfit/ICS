using Examples.Application;
using Examples.Domain;
using Microsoft.EntityFrameworkCore;

namespace Examples.Infrastructure;

public class CookBookDbContext(DbContextOptions<CookBookDbContext> options) : DbContext(options), ICookBookDbContext
{
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ingredient>().Property(ingredient => ingredient.Id).ValueGeneratedNever();

        modelBuilder.Entity<Recipe>(recipe =>
        {
            recipe.Property(r => r.Id).ValueGeneratedNever();
            recipe.Property(r => r.Name).HasConversion(name => name.Value, value => RecipeName.CreateObject(value).Value);
            recipe.HasMany(r => r.Ingredients).WithOne().IsRequired();
        });

        modelBuilder.Entity<RecipeIngredient>(entry =>
        {
            entry.Property(e => e.Id).ValueGeneratedNever();
            entry.HasOne<Ingredient>().WithMany().HasForeignKey(e => e.IngredientId);
        });
    }
}

public class EfRecipeRepository(CookBookDbContext dbContext) : IRecipeRepository
{
    public Task<Recipe?> GetByIdAsync(Guid id)
        => dbContext.Recipes.Include(recipe => recipe.Ingredients).SingleOrDefaultAsync(recipe => recipe.Id == id);

    public void Add(Recipe recipe) => dbContext.Recipes.Add(recipe);
}
