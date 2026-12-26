namespace Examples.Domain;

public record RecipeName
{
    public const int MinLength = 3;

    public string Value { get; }

    private RecipeName(string value) => Value = value;

    public static Result<RecipeName> CreateObject(string value)
        => value.Trim().Length < MinLength
            ? Result<RecipeName>.Failure("Recipe.Name", $"The name needs at least {MinLength} characters.")
            : Result<RecipeName>.Success(new RecipeName(value.Trim()));
}
