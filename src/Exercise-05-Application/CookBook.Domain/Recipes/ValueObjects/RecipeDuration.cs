using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes.ValueObjects;

public record RecipeDuration : IValueObject<TimeSpan>
{
    public TimeSpan Value { get; }

    private RecipeDuration(TimeSpan value)
    {
        Value = value;
    }

    public static Result<RecipeDuration> CreateObject(TimeSpan value)
        => value <= TimeSpan.Zero
            ? Result.Failure<RecipeDuration>(RecipeValueObjectsErrors.RecipeDurationNotPositiveError())
            : Result.Success(new RecipeDuration(value));

    // Queries need to compare two durations.
    public static bool operator <=(RecipeDuration a, RecipeDuration b) => a.Value <= b.Value;
    public static bool operator >=(RecipeDuration a, RecipeDuration b) => a.Value >= b.Value;
}
