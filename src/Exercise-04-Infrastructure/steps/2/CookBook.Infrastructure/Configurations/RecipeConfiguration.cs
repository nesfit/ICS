using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CookBook.Infrastructure.Configurations;

public sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.Property(recipe => recipe.Name)
            .HasConversion(
                name => name.Value,
                value => RecipeName.CreateObject(value).Value);

        builder.Property(recipe => recipe.Duration)
            .HasConversion(
                duration => duration.Value.TotalSeconds,
                value => RecipeDuration.CreateObject(TimeSpan.FromSeconds(value)).Value);

        // The next step.
        builder.Ignore(recipe => recipe.Ingredients);
    }
}
