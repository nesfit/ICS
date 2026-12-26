using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.Recipes;

/// <summary>
/// What the user has chosen above the list. A condition that is null is not used.
/// </summary>
#region filter
public record RecipeFilter
{
    public string? Name { get; init; }
    public RecipeDuration? MaximalDuration { get; init; }
    public RecipeSortParameter SortParameter { get; init; }
    public bool IsSortDescending { get; init; }
}
#endregion

public enum RecipeSortParameter
{
    Name,
    Duration
}
