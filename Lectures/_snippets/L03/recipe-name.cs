public string Value { get; }

private RecipeName(string value)
{
    Value = value;
}

public static Result<RecipeName> CreateObject(string value)
{
    return string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3
        ? Result.Failure<RecipeName>(RecipeValueObjectsErrors.RecipeNameNotInvalidError())
        : Result.Success(new RecipeName(value));
}
