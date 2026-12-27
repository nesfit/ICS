namespace CookBook.Domain.Recipes.Errors;

public static class RecipeErrors
{
    public static Error RecipeMinimumNumberOfIngredientsError() =>
        new("Recipes.MinimumNumberOfIngredientsRequired", $"Recipe must contain at least {Recipe.MinIngredients} ingredient.");

    public static Error RecipeMaximumNumberOfIngredientsError() =>
        new("Recipes.MaximumNumberOfIngredientsExceeded", $"Recipe can not have more than {Recipe.MaxIngredients} ingredients.");

    public static Error RecipeIngredientByEntryIdNotFoundError(Guid entryId) =>
        new("Recipes.RecipeIngredientEntryNotFound", $"Ingredient entry {entryId} not found in the recipe.");

    public static Error CookedInTheFutureError() =>
        new("Recipes.CookedInTheFuture", "The day can not be in the future.");

    public static Error CookedTwiceError() =>
        new("Recipes.CookedTwice", "The recipe is already marked as cooked on this day.");

    public static Error RecipeNotFoundError(Guid id) =>
        new("Recipes.NotFound", $"Recipe {id} not found.");
}
