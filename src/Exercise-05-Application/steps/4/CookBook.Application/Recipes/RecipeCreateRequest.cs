using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.Recipes;

/// <summary>
/// What the user has filled in the form.
/// </summary>
public record RecipeCreateRequest(
    RecipeName Name,
    RecipeDuration Duration,
    IReadOnlyCollection<RecipeIngredientData> Ingredients);
