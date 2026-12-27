namespace CookBook.Application.Recipes;

/// <summary>
/// One row of the list on the screen, nothing more.
/// </summary>
#region response
public record RecipeListResponse(Guid Id, string Name, TimeSpan Duration, int IngredientCount);
#endregion
