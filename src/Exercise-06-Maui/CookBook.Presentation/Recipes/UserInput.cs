using System.Globalization;
using CookBook.Domain;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Presentation.Recipes;

/// <summary>
/// The user writes a text. The domain wants a number that makes sense.
/// </summary>
public static class UserInput
{
    public static Result<RecipeDuration> ParseMinutes(string text)
        => int.TryParse(text, out var minutes)
            ? RecipeDuration.CreateObject(TimeSpan.FromMinutes(minutes))
            : Result.Failure<RecipeDuration>(new Error("UserInput.Minutes", "Write a whole number of minutes."));

    // The decimal separator is a comma in Czech and a point in English. The settings of the computer decide.
    public static Result<IngredientAmount> ParseAmount(string text)
        => decimal.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out var amount)
            ? IngredientAmount.CreateObject(amount)
            : Result.Failure<IngredientAmount>(new Error("UserInput.Amount", "Write a number."));
}
