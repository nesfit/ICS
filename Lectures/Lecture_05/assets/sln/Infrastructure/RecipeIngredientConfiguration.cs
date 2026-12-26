using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lecture05.Infrastructure;

public class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        #region id
        builder.Property(entry => entry.Id).ValueGeneratedNever();
        #endregion

        #region unit
        builder.Property(entry => entry.Unit).HasConversion<string>();
        #endregion
        builder.Property(entry => entry.Amount)
            .HasConversion(
                amount => amount.Value,
                value => IngredientAmount.CreateObject(value).Value);

        #region ingredient
        builder.HasOne<Ingredient>()
            .WithMany()
            .HasForeignKey(entry => entry.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}
