using CookBook.Domain;

namespace CookBook.Export;

// The shape of the data in a file. It can stay the same when the domain changes.
public record RecipeRecord(string Name, RecipeType Type, double Minutes, IReadOnlyList<IngredientRecord> Ingredients);

public record IngredientRecord(string Name, decimal Amount, MeasurementUnit Unit);
