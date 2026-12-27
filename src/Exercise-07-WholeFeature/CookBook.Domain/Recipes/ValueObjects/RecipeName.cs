using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes.ValueObjects;

public record RecipeName : IValueObject<string>
{
    public string Value { get; }

    private RecipeName(string value)
    {
        Value = value;
    }

    public static Result<RecipeName> CreateObject(string value)
        => string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3
            ? Result.Failure<RecipeName>(RecipeValueObjectsErrors.RecipeNameTooShortError())
            : Result.Success(new RecipeName(value));

    // Queries need to work with the name as with a text.
    #region to-string
    public static implicit operator string(RecipeName name) => name.Value;
    #endregion
}
