using CookBook.Domain.Recipes.Enums;

namespace CookBook.Application.Recipes;

/// <summary>
/// Everything that the screen with one recipe shows. The newest day is the first.
/// </summary>
public record RecipeDetailResponse(
    Guid Id,
    string Name,
    TimeSpan Duration,
    IReadOnlyList<RecipeDetailIngredientResponse> Ingredients,
    IReadOnlyList<DateOnly> CookedDays);

public record RecipeDetailIngredientResponse(string Name, decimal Amount, MeasurementUnit Unit);
