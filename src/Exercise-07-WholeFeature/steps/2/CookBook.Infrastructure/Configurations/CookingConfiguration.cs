using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CookBook.Infrastructure.Configurations;

public sealed class CookingConfiguration : IEntityTypeConfiguration<Cooking>
{
    public void Configure(EntityTypeBuilder<Cooking> builder)
    {
        // Ids are created in the domain.
        builder.Property(cooking => cooking.Id).ValueGeneratedNever();
        builder.Property(cooking => cooking.Day);

        // Two windows can save the same day at the same time. The domain can not see it, the database can.
        builder.Property<Guid>("RecipeId");
        builder.HasIndex("RecipeId", nameof(Cooking.Day)).IsUnique();
    }
}
