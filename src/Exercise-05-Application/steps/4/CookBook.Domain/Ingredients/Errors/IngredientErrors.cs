namespace CookBook.Domain.Ingredients.Errors;

public static class IngredientErrors
{
    public static Error IngredientNameEmptyError() =>
        new("Ingredients.NameEmpty", "Ingredient name can not be empty.");

    public static Error IngredientNotFoundError(Guid id) =>
        new("Ingredients.NotFound", $"Ingredient {id} not found.");
}
