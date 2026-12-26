namespace Examples.Domain;

public record RecipeDuration
{
    public TimeSpan Value { get; }

    private RecipeDuration(TimeSpan value) => Value = value;

    public static Result<RecipeDuration> CreateObject(TimeSpan value)
        => value <= TimeSpan.Zero
            ? Result<RecipeDuration>.Failure("Recipe.Duration", "The duration has to be positive.")
            : Result<RecipeDuration>.Success(new RecipeDuration(value));
}
