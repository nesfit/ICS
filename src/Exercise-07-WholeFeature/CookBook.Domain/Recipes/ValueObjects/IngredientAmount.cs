using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes.ValueObjects;

public record IngredientAmount : IValueObject<decimal>
{
    public decimal Value { get; }

    private IngredientAmount(decimal value)
    {
        Value = value;
    }

    public static Result<IngredientAmount> CreateObject(decimal value)
        => value <= 0
            ? Result.Failure<IngredientAmount>(RecipeValueObjectsErrors.IngredientAmountNotPositiveError())
            : Result.Success(new IngredientAmount(value));
}
