using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Presentation.Recipes;

/// <summary>
/// One row of the form: the name for the user, the id for the service.
/// </summary>
public record RecipeFormEntry(Guid IngredientId, string IngredientName, IngredientAmount Amount, MeasurementUnit Unit);
