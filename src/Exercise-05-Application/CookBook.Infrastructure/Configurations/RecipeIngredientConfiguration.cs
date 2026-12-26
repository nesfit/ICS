using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CookBook.Infrastructure.Configurations;

public sealed class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        // Ids are created in the domain. Without this line, an entry added to a saved recipe can not be saved.
        builder.Property(entry => entry.Id).ValueGeneratedNever();

        // Properties without a setter are not found automatically.
        builder.Property(entry => entry.Unit).HasConversion<string>();
        builder.Property(entry => entry.Amount)
            .HasConversion(
                amount => amount.Value,
                value => IngredientAmount.CreateObject(value).Value);

        // The ingredient is another aggregate: the entry knows only its id, and it keeps the ingredient from being deleted.
        builder.HasOne<Ingredient>()
            .WithMany()
            .HasForeignKey(entry => entry.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
