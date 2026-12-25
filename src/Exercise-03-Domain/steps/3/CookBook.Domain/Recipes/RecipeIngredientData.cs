using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Domain.Recipes;

public sealed record RecipeIngredientData(Guid IngredientId, IngredientAmount Amount, MeasurementUnit Unit);
