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

        // The recipe owns its entries. The entry has no property RecipeId, only the table has the column.
        builder.HasMany(recipe => recipe.Ingredients)
            .WithOne()
            .HasForeignKey("RecipeId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(recipe => recipe.Cookings)
            .WithOne()
            .HasForeignKey("RecipeId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
