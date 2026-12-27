using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes;

/// <summary>
/// One day when the recipe was cooked.
/// </summary>
public record Cooking : EntityBase
{
    public DateOnly Day { get; }

    // Only the recipe creates it, so nobody can go around the rules.
    internal Cooking(DateOnly day) : base(Guid.NewGuid())
    {
        Day = day;
    }
}
