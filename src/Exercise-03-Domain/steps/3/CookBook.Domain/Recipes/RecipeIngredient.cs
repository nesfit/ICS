using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes;

public record RecipeIngredient : EntityBase
{
    public Guid IngredientId { get; }
    public IngredientAmount Amount { get; }
    public MeasurementUnit Unit { get; }

    // Only the recipe creates its entries, so the constructor is not public.
    internal RecipeIngredient(Guid ingredientId, IngredientAmount amount, MeasurementUnit unit) : base(Guid.NewGuid())
    {
        IngredientId = ingredientId;
        Amount = amount;
        Unit = unit;
    }
}
