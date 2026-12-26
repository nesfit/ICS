using CookBook.Domain.Ingredients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lecture05.Infrastructure;

#region configuration
public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.Property(ingredient => ingredient.Name).HasMaxLength(100);
        #region unique
        builder.HasIndex(ingredient => ingredient.Name).IsUnique();
        #endregion
    }
}
#endregion
