namespace CookBook.Domain.Recipes.Errors;

public static class RecipeValueObjectsErrors
{
    public static Error RecipeNameTooShortError() =>
        new("RecipeValueObjects.RecipeNameTooShort", "Recipe name must have at least 3 characters.");

    public static Error RecipeDurationNotPositiveError() =>
        new("RecipeValueObjects.RecipeDurationNotPositive", "Duration must be positive.");

    public static Error IngredientAmountNotPositiveError() =>
        new("RecipeValueObjects.IngredientAmountNotPositive", "Amount must be positive.");
}
