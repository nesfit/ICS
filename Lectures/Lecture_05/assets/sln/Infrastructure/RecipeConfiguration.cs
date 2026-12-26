using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lecture05.Infrastructure;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        #region name
        builder.Property(recipe => recipe.Name)
            .HasConversion(
                name => name.Value,                              // to the database
                text => RecipeName.CreateObject(text).Value);    // and back
        #endregion

        builder.Property(recipe => recipe.Duration)
            .HasConversion(
                duration => duration.Value.TotalSeconds,
                seconds => RecipeDuration.CreateObject(TimeSpan.FromSeconds(seconds)).Value);

        #region ingredients
        builder.HasMany(recipe => recipe.Ingredients)
            .WithOne()
            .HasForeignKey("RecipeId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        #endregion
    }
}
