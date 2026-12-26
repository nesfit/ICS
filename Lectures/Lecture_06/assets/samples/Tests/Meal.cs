namespace Lecture06.Tests;

/// <summary>
/// A simple recipe for queries over a list, without the rules of the domain.
/// </summary>
#region meal
public record Meal(string Name, string Type, int Minutes, string[] Ingredients);
#endregion

public static class Meals
{
    #region data
    public static List<Meal> Create() =>
    [
        new("Lemonade",   "Drink",   5,   ["Lemon", "Water"]),
        new("Lemon cake", "Dessert", 60,  ["Lemon", "Water", "Flour"]),
        new("Pancakes",   "Dessert", 20,  ["Water", "Flour"]),
        new("Bread",      "Pastry",  180, ["Water", "Flour"]),
        new("Hot water",  "Drink",   3,   ["Water"])
    ];
    #endregion
}
